namespace Halcyon.Domain.Lines;

/// <summary>One line of a <see cref="LineSearch" /> result.</summary>
/// <param name="Number">The line's position in the input, counting from 1.</param>
/// <param name="Text">The line, without its line break.</param>
/// <param name="IsMatch">Whether the line is a hit itself; <see langword="false" /> for a line shown only as context.</param>
internal sealed record SearchLine(int Number, string Text, bool IsMatch);

/// <summary>Picks out the lines that satisfy a test, with some surrounding lines for context, in the manner of <c>grep</c>.</summary>
internal static class LineSearch
{
    /// <summary>Finds the hits and their context.</summary>
    /// <param name="lines">The input lines.</param>
    /// <param name="isMatch">The test a line must pass to be a hit.</param>
    /// <param name="invert">Make the hits the lines that fail the test instead.</param>
    /// <param name="context">How many lines before and after each hit to include as well; at least 0.</param>
    /// <returns>The hits and the lines around them, in input order, each line once.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="context" /> is negative.</exception>
    public static IReadOnlyList<SearchLine> Find(IReadOnlyList<string> lines, Func<string, bool> isMatch, bool invert, int context)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(isMatch);
        ArgumentOutOfRangeException.ThrowIfNegative(context);
        var hits = lines.Select(line => isMatch(line) != invert).ToList();
        var result = new List<SearchLine>();
        for (var index = 0; index < lines.Count; index++)
        {
            var near = Enumerable.Range(Math.Max(0, index - context), Math.Min(lines.Count - 1, index + context) - Math.Max(0, index - context) + 1);
            if (near.Any(neighbour => hits[neighbour]))
            {
                result.Add(new SearchLine(index + 1, lines[index], hits[index]));
            }
        }

        return result;
    }

    /// <summary>Lays out a search result as text lines.</summary>
    /// <param name="found">The result of <see cref="Find" />.</param>
    /// <param name="numbered">Prefix each line with its number: <c>3:</c> for a hit, <c>2-</c> for a context line.</param>
    /// <param name="separateGroups">Put <c>--</c> between groups of lines that are not next to each other in the input.</param>
    /// <returns>The lines to print.</returns>
    public static IReadOnlyList<string> Format(IReadOnlyList<SearchLine> found, bool numbered, bool separateGroups)
    {
        var output = new List<string>();
        for (var index = 0; index < found.Count; index++)
        {
            if (separateGroups && index > 0 && found[index].Number != found[index - 1].Number + 1)
            {
                output.Add("--");
            }

            var line = found[index];
            output.Add(numbered ? $"{line.Number}{(line.IsMatch ? ':' : '-')}{line.Text}" : line.Text);
        }

        return output;
    }
}
