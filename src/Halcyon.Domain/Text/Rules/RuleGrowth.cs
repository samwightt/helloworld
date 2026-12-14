using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Text.Rules;

/// <summary>
/// Keeps a text rule from inflating the text it was given. Rules trim, normalize and check; none
/// should multiply the text, and a rule that does would let a short value slip past an earlier
/// length check only to be huge when it is used.
/// </summary>
internal static class RuleGrowth
{
    /// <summary>The most a rule may multiply the length of the text it was given.</summary>
    public const int MostFactor = 4;

    /// <summary>The slack, in characters, allowed on top of the factor so tiny texts may still change shape.</summary>
    public const int Slack = 8;

    /// <summary>Gets the longest text a rule may return for an input of the given length.</summary>
    /// <param name="inputLength">The length of the text the rule was given.</param>
    /// <returns>The longest allowed result, in characters.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The length is negative.</exception>
    public static int Allowed(int inputLength)
    {
        Bounds.NotNegative(inputLength, "The length of a text");
        return checked((inputLength * MostFactor) + Slack);
    }

    /// <summary>Checks that a rule did not inflate its text, handing back what the rule returned.</summary>
    /// <param name="rule">The rule that ran.</param>
    /// <param name="place">Where the rule sits in its set.</param>
    /// <param name="before">The text the rule was given.</param>
    /// <param name="after">The text the rule returned.</param>
    /// <returns>The text the rule returned, unchanged.</returns>
    /// <exception cref="InvalidOperationException">The rule returned far more text than it was given.</exception>
    public static string? Verify(ITextRule rule, RulePlace place, string? before, string? after)
    {
        if (before is null || after is null)
        {
            return after;
        }

        if (after.Length <= Allowed(before.Length))
        {
            return after;
        }

        throw Breach.Of($"The text rule {Explanations.Of(rule)} ({place}) inflated the text. {TextExtent.Measure(before)} characters became {TextExtent.Measure(after)}, and no rule may multiply text by more than {MostFactor}.").ToException();
    }
}
