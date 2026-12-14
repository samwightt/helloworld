using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule behind <see cref="TextRules.Printable"/>.</summary>
internal sealed class PrintableRule() : Named("Printable"), ITextRule
{
    /// <inheritdoc />
    public string? Apply(string? text) => text is null ? null : PrintableText.Require(text, "value");
}
