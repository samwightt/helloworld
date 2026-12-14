using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Text;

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
            ArgumentException.ThrowIfNullOrWhiteSpace(text, "value");
            return text;
        }
    }

    /// <summary>The rule that trims text.</summary>
    private sealed class TrimmedRule() : Named("Trimmed"), ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text)
        {
            ArgumentNullException.ThrowIfNull(text, "value");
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
