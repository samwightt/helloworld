using Halcyon.Domain.Patterns.Sequencing;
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
    private ExitCodeRuleSet(Chain<IExitCodeRule<TResult>> rules) => _rules = rules;

    /// <summary>Makes a set from rules.</summary>
    /// <param name="rules">The rules, in the order they are asked; may be empty.</param>
    /// <returns>A set over a copy of <paramref name="rules"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rules"/> or one of its elements is <see langword="null"/>.</exception>
    public static ExitCodeRuleSet<TResult> Of(IEnumerable<IExitCodeRule<TResult>> rules) =>
        new(Chain<IExitCodeRule<TResult>>.Of(Argument.NotNull(rules)));

    /// <summary>Asks the rules in order until one names a code.</summary>
    /// <param name="result">What is being judged.</param>
    /// <returns>The first code a rule names; <see langword="null"/> when every rule declines or there are none.</returns>
    public ExitCode? Decide(TResult result)
    {
        foreach (var rule in _rules.Links)
        {
            if (rule.Decide(result) is { } decided)
            {
                return decided;
            }
        }

        return null;
    }

    /// <summary>Lists the rules, for failures that need to say who was asked.</summary>
    /// <returns>The readable types of the rules in the order they are asked, or "none" for an empty set.</returns>
    public string Describe()
    {
        var names = string.Join(", ", _rules.Links.Select(static rule => Explanations.Of(rule)));
        return names.Length == 0 ? "none" : names;
    }

    /// <inheritdoc />
    public string Explain() => $"First of ({Describe()})";
}
