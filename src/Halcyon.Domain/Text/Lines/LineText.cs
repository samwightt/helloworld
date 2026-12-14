using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Guarding;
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
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "Listing what is wrong with a line needs the text, and 'text' was null.");
        }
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

    /// <summary>Checks that text is one printable line, saying everything that is wrong when it is not.</summary>
    /// <param name="text">The text to check.</param>
    /// <param name="parameterName">The parameter a failure names; defaults to the caller's argument expression.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> has a line break, a control character or an invisible formatting character; the message lists every kind with its position.</exception>
    public static string Require(string? text, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(text))] string? parameterName = null)
    {
        if (text is null)
        {
            throw Absence.Of<string>(parameterName, typeof(LineText));
        }
        var problems = ProblemsWith(text);
        return problems.Count == 0
            ? text
            : throw new ArgumentException($"A line of text must be one printable line. Found {Say(problems)}.", parameterName);
    }

    /// <summary>Checks that text is one printable line of at most a number of visible characters.</summary>
    /// <param name="text">The text to check.</param>
    /// <param name="longest">The most visible characters allowed (see <see cref="Rules.TextRules.Measure"/>); positive.</param>
    /// <param name="parameterName">The parameter a failure names; defaults to the caller's argument expression.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="longest"/> is not positive.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is not a printable line, or is too long; the message lists every fault, and says by how much a long text is over.</exception>
    public static string Require(string? text, int longest, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(text))] string? parameterName = null)
    {
        Bounds.Positive(longest, "The longest allowed line");
        var line = Require(text, parameterName);
        return line.Length <= longest || Rules.TextRules.Measure(line) <= longest
            ? line
            : throw new ArgumentException($"A line of text is at most {longest} characters long here. {Rules.TextRules.Overflow(line, longest)}", parameterName);
    }

    /// <summary>Makes any text fit to be quoted inside a one-line message.</summary>
    /// <param name="text">The text to quote, which may have line breaks, runs of spaces or any length.</param>
    /// <param name="longest">The most visible characters to keep, the ellipsis included; positive.</param>
    /// <returns>
    /// The text with every run of white space (line breaks included) made one space and the ends trimmed;
    /// when that is still longer than <paramref name="longest"/>, its start and an ellipsis. Cut between visible
    /// characters, so an emoji is never split. Empty text stays empty.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="longest"/> is not positive.</exception>
    public static string Squeeze(string text, int longest = int.MaxValue)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "Squeezing a line needs the text, and 'text' was null.");
        }
        Bounds.Positive(longest, "The most characters to squeeze a line to");
        var squeezed = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        var visible = new System.Globalization.StringInfo(squeezed);
        return visible.LengthInTextElements <= longest
            ? squeezed
            : $"{visible.SubstringByTextElements(0, longest - 1).TrimEnd()}…";
    }

    /// <summary>
    /// Makes any text safe to quote inside a message that must itself be printable: like
    /// <see cref="Squeeze"/>, but every control or invisible formatting character (an escape, a bell, a
    /// right-to-left override) is shown as a middle dot, so quoting the culprit never re-introduces it.
    /// </summary>
    /// <param name="text">The text to quote.</param>
    /// <param name="longest">The most visible characters to keep, the ellipsis included; positive.</param>
    /// <returns>The squeezed text with each non-printable character replaced by <c>·</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="longest"/> is not positive.</exception>
    public static string Safely(string text, int longest = int.MaxValue) => Squeeze(Hidden(text), longest);

    /// <summary>
    /// Makes a short piece of text, such as a separator, safe to quote exactly: like <see cref="Safely"/>, but spaces are kept
    /// as they are (a separator of ", " must not be shown as ","), and only line breaks, which would break the message, become dots.
    /// </summary>
    /// <param name="text">The text to quote.</param>
    /// <param name="longest">The most visible characters to keep, the ellipsis included; positive.</param>
    /// <returns>The text with every hidden character and line break shown as <c>·</c>, cut to <paramref name="longest"/> characters with an ellipsis if longer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="longest"/> is not positive.</exception>
    public static string Verbatim(string text, int longest = int.MaxValue)
    {
        Bounds.Positive(longest, "The most characters to show of a line");
        var shown = Hidden(text).Replace('\n', '·').Replace('\r', '·');
        var visible = new System.Globalization.StringInfo(shown);
        return visible.LengthInTextElements <= longest ? shown : $"{visible.SubstringByTextElements(0, longest - 1)}…";
    }

    /// <summary>Shows each control, invisible formatting or private-use character as a middle dot.</summary>
    /// <param name="text">The text to make safe.</param>
    /// <returns>The text with those characters replaced; white space is left alone.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    private static string Hidden(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "Making control characters visible needs the text, and 'text' was null.");
        }
        return string.Create(text.Length, text, static (span, source) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                var category = char.GetUnicodeCategory(source[i]);
                var hidden = char.IsControl(source[i]) && !char.IsWhiteSpace(source[i])
                    || category is System.Globalization.UnicodeCategory.Format or System.Globalization.UnicodeCategory.PrivateUse;
                span[i] = hidden ? '·' : source[i];
            }
        });
    }

    /// <summary>Joins problems into one phrase for a message.</summary>
    /// <param name="problems">The phrases from <see cref="ProblemsWith"/>.</param>
    /// <returns>The phrases joined with " and also ", or "nothing wrong" when there are none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="problems"/> is <see langword="null"/>.</exception>
    public static string Say(IReadOnlyList<string> problems)
    {
        if (problems is null)
        {
            throw new ArgumentNullException(nameof(problems), "Saying what is wrong with a line needs the list of problems, and 'problems' was null.");
        }
        return problems.Count == 0 ? "nothing wrong" : string.Join(" and also ", problems);
    }
}
