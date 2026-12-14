using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

using Halcyon.Domain.Text.Rules.Standard;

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

    /// <summary>The rule that refuses text longer than <see cref="LongestText"/> characters.</summary>
    public static ITextRule Bounded { get; } = new BoundedRule(LongestText);

    /// <summary>Makes a rule that refuses text longer than a limit, for values whose natural size is not that of a name.</summary>
    /// <param name="limit">The most characters allowed; positive.</param>
    /// <returns>A rule named "Bounded" that refuses longer text and says by how much.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is not positive.</exception>
    public static ITextRule AtMost(int limit)
    {
        return new BoundedRule(limit);
    }



    /// <summary>The rule that refuses control and invisible formatting characters.</summary>
    public static ITextRule Printable { get; } = new PrintableRule();

}
