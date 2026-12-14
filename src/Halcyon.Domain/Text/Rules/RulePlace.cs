using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Text.Rules;

/// <summary>Where one rule sits in a rule set, so a refusal can say which rule spoke and how many there were.</summary>
/// <param name="Position">The zero-based position of the rule.</param>
/// <param name="Count">How many rules the set holds.</param>
internal readonly record struct RulePlace
{
    /// <summary>Records a place, refusing a position outside the set.</summary>
    /// <param name="position">The zero-based position of the rule.</param>
    /// <param name="count">How many rules the set holds; at least one.</param>
    /// <exception cref="ArgumentOutOfRangeException">The count is below one, or the position is not within the set.</exception>
    public RulePlace(int position, int count)
    {
        Bounds.AtLeast(count, 1, "The number of rules in a set");
        Bounds.Within(position, count, "The position of a rule");
        Position = position;
        Count = count;
    }

    /// <summary>Gets the zero-based position of the rule.</summary>
    public int Position { get; }

    /// <summary>Gets how many rules the set holds.</summary>
    public int Count { get; }

    /// <summary>Describes the place as "the only rule" or "rule 2 of 5".</summary>
    /// <returns>The words for the place.</returns>
    public override string ToString() => Count == 1 ? "the only rule" : new Ordinal(Position, Count).Of("rule");
}
