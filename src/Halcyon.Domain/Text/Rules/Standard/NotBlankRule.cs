using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule behind <see cref="TextRules.NotBlank"/>: refuses missing, empty or whitespace-only text.</summary>
internal sealed class NotBlankRule() : ValueRule("NotBlank", MissingText.Judge)
{
    /// <inheritdoc />
    /// <exception cref="ArgumentException">The text is empty or whitespace only.</exception>
    protected override string Transform(string text)
    {
        Presence.NotBlank(text, "The value", "value");
        return text;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Always: blank text is exactly what this rule refuses.</exception>
    protected override string? WhenMissing()
    {
        Presence.NotBlank(null, "The value", "value");
        return null;
    }
}
