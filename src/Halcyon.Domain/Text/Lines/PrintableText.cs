using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using System.Globalization;

namespace Halcyon.Domain.Text.Lines;

/// <summary>
/// The rule that text meant to be shown must be shown: free of control characters (an escape or a
/// bell would be sent to the terminal and acted on) and of invisible formatting characters
/// (zero-width marks and right-to-left overrides would hide or reorder what a reader sees). The
/// companion of <see cref="SingleLineText"/>, which keeps text to one line; between them a value is
/// safe to put in a line of output.
/// </summary>
internal static class PrintableText
{
    /// <summary>Checks that text can be printed as it stands.</summary>
    /// <param name="text">The text to check.</param>
    /// <param name="parameterName">The parameter a failure names; defaults to the caller's argument expression.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> has an unprintable character; the message gives its code and one-based position, and how many more there are.</exception>
    public static string Require(string? text, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(text))] string? parameterName = null)
    {
        if (text is null)
        {
            throw Absence.Of<string>(parameterName, typeof(PrintableText));
        }
        var problem = ProblemWith(text);
        if (problem is not null)
        {
            throw new ArgumentException($"Text to print cannot contain a control or invisible formatting character. Found {problem}.", parameterName);
        }

        return text;
    }

    /// <summary>Finds the unprintable characters of text without throwing, for callers that report them in their own words.</summary>
    /// <param name="text">The text to look through.</param>
    /// <param name="ignoreLineBreaks">Leave carriage returns and line feeds to <see cref="SingleLineText"/>, so a caller that runs both checks does not report one break twice.</param>
    /// <returns>"U+001B at position 3" for the first one, with " and 2 more" when there are others; <see langword="null"/> when the text is printable.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string? ProblemWith(string text, bool ignoreLineBreaks = false)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "Looking for unprintable characters needs the text, and 'text' was null.");
        }
        var first = -1;
        var others = 0;
        for (var at = 0; at < text.Length; at++)
        {
            if (!IsUnprintable(text[at]) || (ignoreLineBreaks && text[at] is '\r' or '\n'))
            {
                continue;
            }

            if (first < 0)
            {
                first = at;
            }
            else
            {
                others++;
            }
        }

        if (first < 0)
        {
            return null;
        }

        var found = $"{Describe(text[first])} at position {first + 1}";
        return others == 0 ? found : $"{found} and {others} more";
    }

    /// <summary>Tells whether a character would be acted on or hidden by a terminal rather than shown.</summary>
    /// <param name="character">The character to judge.</param>
    /// <returns><see langword="true"/> for control characters and for the Unicode "format" category.</returns>
    /// <summary>The control and invisible characters people meet most, by the name they would look them up under.</summary>
    private static readonly IReadOnlyDictionary<char, string> KnownNames = new Dictionary<char, string>
    {
        ['\0'] = "null",
        ['\a'] = "bell",
        ['\b'] = "backspace",
        ['\t'] = "tab",
        ['\n'] = "line feed",
        ['\f'] = "form feed",
        ['\r'] = "carriage return",
        ['\u001B'] = "escape",
        ['\u007F'] = "delete",
        ['\u200B'] = "zero width space",
        ['\u200E'] = "left-to-right mark",
        ['\u202E'] = "right-to-left override",
        ['\uFEFF'] = "byte order mark",
    };

    /// <summary>Words a character for a message: its code point and, when it is a familiar one, its name.</summary>
    /// <param name="character">The character to describe.</param>
    /// <returns>"U+001B (escape)", or just "U+0090" for a character without a familiar name.</returns>
    private static string Describe(char character)
    {
        var code = $"U+{(int)character:X4}";
        return KnownNames.TryGetValue(character, out var name) ? $"{code} ({name})" : code;
    }

    private static bool IsUnprintable(char character) =>
        char.IsControl(character) || char.GetUnicodeCategory(character) == UnicodeCategory.Format;
}
