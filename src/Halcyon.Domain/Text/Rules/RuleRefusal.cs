using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Text.Rules;

/// <summary>Builds the failures a rule set raises when one of its rules refuses or loses the text.</summary>
internal static class RuleRefusal
{
    /// <summary>Wraps a rule's own refusal so it names the rule and its place.</summary>
    /// <param name="rule">The rule that refused.</param>
    /// <param name="place">Where the rule sits in its set.</param>
    /// <param name="failure">What the rule threw.</param>
    /// <returns>An exception that keeps the parameter name and the original failure.</returns>
    public static ArgumentException Refused(ITextRule rule, RulePlace place, ArgumentException failure)
    {
        Argument.NotNull(rule, typeof(RuleRefusal));
        Argument.NotNull(failure, typeof(RuleRefusal));
        return new ArgumentException($"The text rule {Explanations.Of(rule)} ({place}) refused the text: {ArgumentFailures.Reason(failure)}", failure.ParamName, failure);
    }

    /// <summary>Builds the failure for a rule that turned text into nothing.</summary>
    /// <param name="rule">The rule that dropped the text.</param>
    /// <param name="place">Where the rule sits in its set.</param>
    /// <param name="rules">A description of the whole set.</param>
    /// <returns>The breach, ready to throw.</returns>
    /// <exception cref="ArgumentException">The description of the set is blank.</exception>
    public static Exception Dropped(ITextRule rule, RulePlace place, string rules)
    {
        Argument.NotNull(rule, typeof(RuleRefusal));
        Presence.NotBlank(rules, "The description of a rule set", nameof(rules));
        return Breach.Of($"The text rule {Explanations.Of(rule)} ({place}) dropped the text it was given. Rules: {rules}.").ToException();
    }
}
