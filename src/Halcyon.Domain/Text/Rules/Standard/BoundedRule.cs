using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>The rule behind <see cref="TextRules.Bounded"/> and <see cref="TextRules.AtMost(int)"/>.</summary>
internal sealed class BoundedRule : ValueRule
{
    /// <summary>The most characters allowed.</summary>
    private readonly int _limit;

    /// <summary>Makes a rule that refuses text longer than a limit.</summary>
    /// <param name="limit">The most characters allowed; positive.</param>
    /// <exception cref="ArgumentOutOfRangeException">The limit is not positive.</exception>
    public BoundedRule(int limit) : base("Bounded", MissingText.PassOn) => _limit = Bounds.Positive(limit, "The limit of a bounded text rule");

    /// <inheritdoc />
    /// <exception cref="ArgumentException">The text is longer than the limit; the message says by how much.</exception>
    protected override string Transform(string text) => !TextExtent.Exceeds(text, _limit)
        ? text
        : throw new ArgumentException($"Text is at most {_limit} characters long. {TextExtent.Overflow(text, _limit)}", "value");
}
