namespace Halcyon.Domain.Text.Wrapping;

/// <summary>
/// Reflows text to a fixed width: words are greedily packed onto lines no wider than the width and each line is then aligned.
/// Blank lines separate paragraphs and are preserved. A word longer than the width gets a line to itself rather than being cut.
/// This is the one wrapping implementation: <c>wrap</c> uses the aligned overload, while <c>lorem --wrap</c>, <c>markov --wrap</c>,
/// <c>columns</c> and the Lua <c>halcyon.wrap</c> use the plain-text overload with its narrower accepted range.
/// </summary>
internal static class TextWrapper
{
    /// <summary>The narrowest width the plain-text overload accepts, so every line can hold at least a short word.</summary>
    public const int LeastWidth = 8;

    /// <summary>The widest width accepted.</summary>
    public const int MostWidth = 1000;

    /// <summary>Wraps text left-aligned and returns it as one string.</summary>
    /// <param name="text">The text to wrap; line breaks inside a paragraph count as spaces.</param>
    /// <param name="width">The most characters on a line, from <see cref="LeastWidth" /> to <see cref="MostWidth" />. A word longer than this sits alone on a line.</param>
    /// <returns>The wrapped text, lines joined by <c>\n</c>, with a blank line between paragraphs.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width" /> is outside the allowed range.</exception>
    public static string Wrap(string text, int width)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (width is < LeastWidth or > MostWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, $"Wrap to a width between {LeastWidth} and {MostWidth}.");
        }

        return string.Join('\n', Wrap(text, width, TextAlignment.Left));
    }

    /// <summary>Wraps <paramref name="text" /> to <paramref name="width" /> columns.</summary>
    /// <param name="text">The text to reflow; line breaks inside a paragraph are treated as spaces.</param>
    /// <param name="width">The line width in characters; at least 1.</param>
    /// <param name="alignment">How each line is placed within the width.</param>
    /// <returns>The wrapped lines, with an empty string between paragraphs. Empty when the text has no words.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width" /> is less than 1.</exception>
    public static IReadOnlyList<string> Wrap(string text, int width, TextAlignment alignment)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        var result = new List<string>();
        foreach (var paragraph in Paragraphs(text))
        {
            if (result.Count > 0)
            {
                result.Add(string.Empty);
            }

            var lines = Pack(paragraph, width);
            for (var index = 0; index < lines.Count; index++)
            {
                var isLast = index == lines.Count - 1;
                result.Add(Align(lines[index], width, alignment, isLast));
            }
        }

        return result;
    }

    private static IEnumerable<string[]> Paragraphs(string text)
    {
        var current = new List<string>();
        foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
        {
            var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                if (current.Count > 0)
                {
                    yield return current.ToArray();
                    current.Clear();
                }

                continue;
            }

            current.AddRange(words);
        }

        if (current.Count > 0)
        {
            yield return current.ToArray();
        }
    }

    private static List<List<string>> Pack(string[] words, int width)
    {
        var lines = new List<List<string>>();
        var length = 0;
        foreach (var word in words)
        {
            if (lines.Count > 0 && length + 1 + word.Length <= width)
            {
                lines[^1].Add(word);
                length += 1 + word.Length;
            }
            else
            {
                lines.Add([word]);
                length = word.Length;
            }
        }

        return lines;
    }

    private static string Align(List<string> words, int width, TextAlignment alignment, bool isLast)
    {
        var line = string.Join(' ', words);
        var spare = Math.Max(0, width - line.Length);
        return alignment switch
        {
            TextAlignment.Right => new string(' ', spare) + line,
            TextAlignment.Center => new string(' ', spare / 2) + line,
            TextAlignment.Justify when !isLast && words.Count > 1 => Justify(words, width),
            _ => line,
        };
    }

    private static string Justify(List<string> words, int width)
    {
        var gaps = words.Count - 1;
        var spaces = width - words.Sum(word => word.Length);
        var builder = new System.Text.StringBuilder(words[0]);
        for (var gap = 0; gap < gaps; gap++)
        {
            var size = spaces / gaps + (gap < spaces % gaps ? 1 : 0);
            builder.Append(' ', Math.Max(1, size)).Append(words[gap + 1]);
        }

        return builder.ToString();
    }
}
