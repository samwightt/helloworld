using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule that trims text.</summary>
internal sealed class TrimmedRule() : ValueRule("Trimmed", MissingText.Refuse)
{
    /// <inheritdoc />
    protected override string Transform(string text) => text.Trim();
}
