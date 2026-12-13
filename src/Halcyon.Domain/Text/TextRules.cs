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

    /// <summary>The rule that refuses blank text.</summary>
    private sealed class NotBlankRule : ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text, "value");
            return text;
        }
    }

    /// <summary>The rule that trims text.</summary>
    private sealed class TrimmedRule : ITextRule
    {
        /// <inheritdoc />
        public string? Apply(string? text)
        {
            ArgumentNullException.ThrowIfNull(text, "value");
            return text.Trim();
        }
    }
}
