using System.Text;

namespace Halcyon.Domain.Generation;

/// <summary>Breaks text into lines of at most a given width, at spaces, keeping blank lines between paragraphs.</summary>
internal static class TextWrapper
{
    /// <summary>The narrowest width accepted, so every line can hold at least a short word.</summary>
    public const int LeastWidth = 8;

    /// <summary>The widest width accepted.</summary>
    public const int MostWidth = 1000;

    /// <summary>Wraps each paragraph (a block separated from the next by a blank line) on its own.</summary>
    /// <param name="text">The text to wrap; line breaks inside a paragraph count as spaces.</param>
    /// <param name="width">The most characters on a line, from <see cref="LeastWidth"/> to <see cref="MostWidth"/>. A word longer than this sits alone on a line.</param>
    /// <returns>The wrapped text, lines joined by <c>\n</c>, with a blank line between paragraphs.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> is outside the allowed range.</exception>
    public static string Wrap(string text, int width)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (width is < LeastWidth or > MostWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, $"Wrap to a width between {LeastWidth} and {MostWidth}.");
        }

        var paragraphs = text.Replace("\r\n", "\n").Split("\n\n");
        return string.Join("\n\n", paragraphs.Select(paragraph => WrapParagraph(paragraph, width)));
    }

    private static string WrapParagraph(string paragraph, int width)
    {
        var lines = new List<string>();
        var line = new StringBuilder();
        foreach (var word in paragraph.Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > width)
            {
                lines.Add(line.ToString());
                line.Clear();
            }

            if (line.Length > 0)
            {
                line.Append(' ');
            }

            line.Append(word);
        }

        if (line.Length > 0)
        {
            lines.Add(line.ToString());
        }

        return string.Join('\n', lines);
    }
}
