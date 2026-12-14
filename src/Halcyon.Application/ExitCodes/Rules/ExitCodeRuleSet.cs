using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Application.Failures;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.ExitCodes.Rules;

/// <summary>
/// An ordered set of <see cref="IExitCodeRule{TResult}"/>s that answers as one rule (a Composite
/// over a <see cref="Chain{TLink}"/>): the first rule that names a code wins and the rest are
/// never asked. Owns the two things a policy needs to know about its rules, "what is the first
/// answer" and "which rules were there", so the policy only decides what to do when nobody answers.
/// </summary>
/// <typeparam name="TResult">What the rules judge.</typeparam>
internal sealed class ExitCodeRuleSet<TResult> : IExitCodeRule<TResult>, IExplained
{
    /// <summary>The rules, in the order they are asked.</summary>
    private readonly Chain<IExitCodeRule<TResult>> _rules;

    /// <summary>Creates a set over rules that have already been chained.</summary>
    /// <param name="rules">The rules, in order.</param>
    /// <exception cref="InvalidOperationException">A rule that always decides is followed by another rule, which could never run.</exception>
    private ExitCodeRuleSet(Chain<IExitCodeRule<TResult>> rules)
    {
        _rules = rules;
        var shadowing = rules.Links.ToList().FindIndex(static rule => rule.AlwaysDecides);
        if (shadowing >= 0 && shadowing < rules.Links.Count - 1)
        {
            throw Breach.Of(
                $"Rule {shadowing + 1} ({Explanations.Of(rules.Links[shadowing])}) decides every result, " +
                $"so rule {shadowing + 2} ({Explanations.Of(rules.Links[shadowing + 1])}) could never run. Rules: {Describe()}.").ToException();
        }
    }

    /// <summary>Makes a set from rules.</summary>
    /// <param name="rules">The rules, in the order they are asked; may be empty.</param>
    /// <returns>A set over a copy of <paramref name="rules"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rules"/> or one of its elements is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A rule that always decides is followed by another rule.</exception>
    public static ExitCodeRuleSet<TResult> Of(IEnumerable<IExitCodeRule<TResult>> rules) =>
        new(Chain<IExitCodeRule<TResult>>.Of(Argument.NotNull(rules)));

    /// <summary>Asks the rules in order until one names a code.</summary>
    /// <param name="result">What is being judged.</param>
    /// <returns>The first code a rule names; <see langword="null"/> when every rule declines or there are none.</returns>
    /// <exception cref="InvalidOperationException">A rule threw something that is not fatal; the message says which rule, and the original is the inner exception.</exception>
    public ExitCode? Decide(TResult result)
    {
        for (var position = 0; position < _rules.Links.Count; position++)
        {
            if (Ask(position, result) is { } decided)
            {
                return decided;
            }
        }

        return null;
    }

    /// <summary>Asks one rule, naming it if it fails, so a broken rule is not an anonymous exception from the middle of the exit path.</summary>
    /// <param name="position">The zero-based position of the rule.</param>
    /// <param name="result">What is being judged.</param>
    /// <returns>What the rule decided.</returns>
    /// <exception cref="InvalidOperationException">The rule threw something that is not fatal.</exception>
    private ExitCode? Ask(int position, TResult result)
    {
        var rule = _rules.Links[position];
        try
        {
            return rule.Decide(result);
        }
        catch (Exception failure) when (!FatalFailures.Includes(failure))
        {
            throw new InvalidOperationException(
                $"{new Ordinal(position, _rules.Links.Count).Starting("rule")} ({Explanations.Of(rule)}) failed: {FailureMessage.From(failure)}", failure);
        }
    }

    /// <summary>Lists the rules, for failures that need to say who was asked.</summary>
    /// <returns>The readable types of the rules in the order they are asked, or "none" for an empty set.</returns>
    /// <summary>Says, rule by rule, why none of the rules decided a result.</summary>
    /// <param name="result">The result no rule decided.</param>
    /// <returns>For example "rule 1 (When names its greeting: 0 (success)) declined: names its greeting not met.", with "it gave no reason" for a rule that cannot say, and "There are no rules." for an empty set.</returns>
    public string WhyUndecided(TResult result)
    {
        if (_rules.Links.Count == 0)
        {
            return "There are no rules.";
        }

        var reasons = _rules.Links.Take(MostReasons).Select((rule, position) =>
            $"rule {position + 1} ({Explanations.Of(rule)}) declined: {rule.WhyNot(result) ?? "it gave no reason"}").ToList();
        if (_rules.Links.Count > MostReasons)
        {
            reasons.Add($"and {_rules.Links.Count - MostReasons} more rules declined");
        }

        return $"{string.Join("; ", reasons)}.";
    }

    /// <summary>The most rules <see cref="WhyUndecided"/> gives a reason for; the rest are counted.</summary>
    public const int MostReasons = 5;

    /// <inheritdoc />
    public string? WhyNot(TResult result) => WhyUndecided(result);

    public string Describe()
    {
        var names = string.Join(", ", _rules.Links.Select(static rule => Explanations.Of(rule)));
        return names.Length == 0 ? "none" : names;
    }

    /// <inheritdoc />
    public string Explain() => $"First of ({Describe()})";
}
