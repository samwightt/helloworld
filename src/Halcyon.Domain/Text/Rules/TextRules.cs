using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Text.Rules;

/// <summary>
/// The standard rules for domain text, one named instance per concern, so the order they apply in is
/// stated as vocabulary ("present, then trimmed") where the rule is assembled.
/// </summary>
internal static class TextRules
{
    /// <summary>The rule that refuses missing, empty or whitespace-only text.</summary>
    public static ITextRule NotBlank { get; } = new NotBlankRule();

    /// <summary>The rule that removes surrounding whitespace; it requires text that is present.</summary>
    public static ITextRule Trimmed { get; } = new TrimmedRule();

    /// <summary>The rule that text stays on one line; it follows trimming, so only a break inside the text counts.</summary>
    public static ITextRule SingleLine { get; } = new SingleLineRule();

    /// <summary>The longest text a value may hold; a name or a salutation is a word or a few, not a document.</summary>
    public const int LongestText = 200;

    /// <summary>
    /// The rule that puts text in Unicode normalization form C, so the same word typed with a
    /// combining accent ("e" then U+0301) and with the single accented letter ("é") becomes one
    /// string, and values built from them are equal.
    /// </summary>
    public static ITextRule Composed { get; } = new ComposedRule();

    /// <summary>The rule behind <see cref="Composed"/>.</summary>
    private sealed class ComposedRule() : Named("Composed"), ITextRule
    {
        /// <inheritdoc />
        /// <exception cref="ArgumentException">The text is not valid Unicode (for example a lone surrogate); the parameter is named "value".</exception>
        public string? Apply(string? text)
        {
            try
            {
                return text?.Normalize(System.Text.NormalizationForm.FormC);
            }
            catch (ArgumentException problem)
            {
                throw new ArgumentException($"Text must be valid Unicode. {problem.Message}", "value", problem);
            }
        }
    }

    /// <summary>The rule that refuses text longer than <see cref="LongestText"/> characters.</summary>
    public static ITextRule Bounded { get; } = new BoundedRule(LongestText);

    /// <summary>Makes a rule that refuses text longer than a limit, for values whose natural size is not that of a name.</summary>
    /// <param name="limit">The most characters allowed; positive.</param>
    /// <returns>A rule named "Bounded" that refuses longer text and says by how much.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is not positive.</exception>
    public static ITextRule AtMost(int limit)
    {
        Bounds.Positive(limit, "The limit of a bounded text rule");
        return new BoundedRule(limit);
    }

    /// <summary>
    /// Measures text the way a reader counts it: in visible characters (Unicode text elements), so
    /// a letter with a combining accent, an emoji or a flag counts as one however many UTF-16 code
    /// units it takes, and a limit means the same for every script.
    /// </summary>
    /// <param name="text">The text to measure.</param>
    /// <returns>How many visible characters the text has.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static int Measure(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "There is no text to measure.");
        }

        return IsPlain(text) ? text.Length : new System.Globalization.StringInfo(text).LengthInTextElements;
    }

    /// <summary>
    /// Says whether every character of a text is a letter, digit, symbol or space that stands alone, so the
    /// number of visible characters is simply its length and no text-element scan is needed.
    /// </summary>
    /// <param name="text">The text to look at.</param>
    /// <returns>
    /// <see langword="true"/> when every character is printable ASCII or lies between U+00A0 and U+02FF (before
    /// the combining marks); control characters (a line break joins two code units into one), surrogates and
    /// anything that can combine with its neighbour make it <see langword="false"/>.
    /// </returns>
    private static bool IsPlain(string text)
    {
        foreach (var character in text)
        {
            if (character is not (>= ' ' and <= '~') && character is not (>= '\u00A0' and < '\u0300'))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The rule behind <see cref="Bounded"/> and <see cref="AtMost"/>.</summary>
    /// <param name="limit">The most characters allowed.</param>
    /// <summary>The longest start of an over-long text a message quotes.</summary>
    private const int Quoted = 24;

    /// <summary>Says how a text overshoots its limit, for the message of a refusal.</summary>
    /// <param name="text">The text that is too long.</param>
    /// <param name="limit">The most characters it may have.</param>
    /// <returns>
    /// "This is 3 too many. It starts "Dear Valued Cus…" and the part over the limit starts "ber One"." and, when some characters are made of several code
    /// units (an accent, an emoji), a note that each visible character is counted once.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Overflow(string text, int limit)
    {
        var measured = Measure(text);
        return $"This is {measured - limit} too many. It starts \"{Excerpt(text)}\"{PartOver(text, limit, measured)}.{CountingNote(text, measured)}";
    }

    /// <summary>Shortens a text to what a message quotes.</summary>
    /// <param name="text">The text to quote.</param>
    /// <returns>The text with its whitespace squeezed, cut to <see cref="Quoted"/> visible characters with an ellipsis.</returns>
    private static string Excerpt(string text) => LineText.Squeeze(text, Quoted);

    /// <summary>Says where the part over the limit begins, so the reader can see what would be lost.</summary>
    /// <param name="text">The text that is too long.</param>
    /// <param name="limit">The most characters it may have.</param>
    /// <param name="measured">How many visible characters the text has.</param>
    /// <returns>' and the part over the limit starts "ber One"', or nothing when the text is not over the limit.</returns>
    private static string PartOver(string text, int limit, int measured) =>
        measured <= limit
            ? string.Empty
            : $" and the part over the limit starts \"{Excerpt(new System.Globalization.StringInfo(text).SubstringByTextElements(limit))}\"";

    /// <summary>Explains the counting when a text has characters made of several code units.</summary>
    /// <param name="text">The text.</param>
    /// <param name="measured">How many visible characters the text has.</param>
    /// <returns>A sentence saying each visible character counts once, or nothing when every character is one code unit.</returns>
    private static string CountingNote(string text, int measured) =>
        measured == text.Length ? string.Empty : " Each visible character counts once, however many code units it takes.";

    private sealed class BoundedRule(int limit) : Named("Bounded"), ITextRule
    {
        /// <inheritdoc />
        /// <exception cref="ArgumentException">The text is longer than the limit; the message says by how much.</exception>
        public string? Apply(string? text) => text is null || text.Length <= limit || Measure(text) <= limit
            ? text
            : throw new ArgumentException($"Text is at most {limit} characters long. {Overflow(text, limit)}", "value");
    }

    /// <summary>The rule that refuses control and invisible formatting characters.</summary>
    public static ITextRule Printable { get; } = new PrintableRule();

    /// <summary>The rule behind <see cref="Printable"/>.</summary>
    private sealed class PrintableRule() : Named("Printable"), ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text) => text is null ? null : PrintableText.Require(text, "value");
    }

    /// <summary>The rule that refuses blank text.</summary>
    private sealed class NotBlankRule() : Named("NotBlank"), ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text)
        {
            Presence.NotBlank(text, "The value", "value");
            return text;
        }
    }

    /// <summary>The rule that trims text.</summary>
    private sealed class TrimmedRule() : Named("Trimmed"), ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text)
        {
            if (text is null)
            {
                throw Absence.Of<string>("value", typeof(TrimmedRule));
            }
            return text.Trim();
        }
    }

    /// <summary>Refuses text that holds a line break, handing everything else on unchanged.</summary>
    private sealed class SingleLineRule() : Named("SingleLine"), ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text) => text is null ? null : SingleLineText.Require(text, "value");
    }
}
