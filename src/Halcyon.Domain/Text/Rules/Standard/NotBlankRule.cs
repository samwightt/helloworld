using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule that refuses blank text.</summary>
internal sealed class NotBlankRule() : Named("NotBlank"), ITextRule
{
    /// <inheritdoc />
    public string? Apply(string? text)
    {
        Presence.NotBlank(text, "The value", "value");
        return text;
    }
}
