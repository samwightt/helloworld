using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule that trims text.</summary>
internal sealed class TrimmedRule() : Named("Trimmed"), ITextRule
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
