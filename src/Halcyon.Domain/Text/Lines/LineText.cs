using Halcyon.Domain.Text;
namespace Halcyon.Domain.Text.Lines;

/// <summary>
/// The checks that make text fit to be one printed line, gathered: no line break
/// (<see cref="SingleLineText"/>), and no control or invisible formatting character
/// (<see cref="PrintableText"/>). A caller that wants to say everything wrong with a line at once,
/// rather than the first thing, asks here instead of repeating the individual checks.
/// </summary>
internal static class LineText
{
    /// <summary>Finds everything that stops text being one printable line.</summary>
    /// <param name="text">The text to look through.</param>
    /// <returns>
    /// One phrase per kind of problem found, line breaks first: "a line feed at position 3",
    /// "U+001B at position 5 and 1 more"; empty when the text is a printable line.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> ProblemsWith(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var problems = new List<string>(2);
        if (SingleLineText.ProblemWith(text) is { } lineBreak)
        {
            problems.Add(lineBreak);
        }

        if (PrintableText.ProblemWith(text, ignoreLineBreaks: true) is { } unprintable)
        {
            problems.Add(unprintable);
        }

        return problems;
    }

    /// <summary>Joins problems into one phrase for a message.</summary>
    /// <param name="problems">The phrases from <see cref="ProblemsWith"/>.</param>
    /// <returns>The phrases joined with " and also ", or "nothing wrong" when there are none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="problems"/> is <see langword="null"/>.</exception>
    public static string Say(IReadOnlyList<string> problems)
    {
        ArgumentNullException.ThrowIfNull(problems);
        return problems.Count == 0 ? "nothing wrong" : string.Join(" and also ", problems);
    }
}
