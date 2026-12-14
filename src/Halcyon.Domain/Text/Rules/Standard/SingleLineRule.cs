using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>Refuses text that holds a line break, handing everything else on unchanged.</summary>
internal sealed class SingleLineRule() : Named("SingleLine"), ITextRule
{
    /// <inheritdoc />
    public string? Apply(string? text) => text is null ? null : SingleLineText.Require(text, "value");
}
