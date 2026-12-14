using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;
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



    /// <summary>The rule behind <see cref="Bounded"/> and <see cref="AtMost"/>.</summary>
    /// <param name="limit">The most characters allowed.</param>
    private sealed class BoundedRule(int limit) : Named("Bounded"), ITextRule
    {
        /// <inheritdoc />
        /// <exception cref="ArgumentException">The text is longer than the limit; the message says by how much.</exception>
        public string? Apply(string? text) => text is null || !TextExtent.Exceeds(text, limit)
            ? text
            : throw new ArgumentException($"Text is at most {limit} characters long. {TextExtent.Overflow(text, limit)}", "value");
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
