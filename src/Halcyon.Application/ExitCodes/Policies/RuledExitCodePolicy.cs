using Halcyon.Domain.Text;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Rules;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Application.ExitCodes.Policies;

/// <summary>
/// An exit code policy that asks an ordered chain of <see cref="IExitCodeRule{TResult}"/>s and uses
/// the first code one of them names. The first rule to decide ends the matter, so later rules are
/// not consulted, and a chain in which none decides is a breach of the policy's promise to always
/// answer, reported as such instead of as a missing code.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal sealed class RuledExitCodePolicy<TResult> : IExitCodePolicy<TResult>
{
    /// <summary>The breach of a chain whose rules all decline.</summary>
    private static readonly Breach Undecided = Breach.Of("No exit code rule decided the exit code.");

    /// <summary>The rules, in the order they are asked.</summary>
    private readonly ExitCodeRuleSet<TResult> _rules;

    /// <summary>Creates a policy over a chain of rules.</summary>
    /// <param name="rules">The rules, in order.</param>
    private RuledExitCodePolicy(ExitCodeRuleSet<TResult> rules) => _rules = rules;

    /// <summary>Makes a policy from rules.</summary>
    /// <param name="rules">The rules, in the order they are asked.</param>
    /// <returns>A policy answering with the first code a rule names.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rules"/> or one of its elements is <see langword="null"/>.</exception>
    public static RuledExitCodePolicy<TResult> Of(IEnumerable<IExitCodeRule<TResult>> rules) =>
        new(ExitCodeRuleSet<TResult>.Of(rules));

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No rule decided the code.</exception>
    public ExitCode CodeFor(TResult result) =>
        _rules.Decide(result) ?? throw Breach.Of($"{Undecided.Message} Consulted: {_rules.Describe()}. For a {TypeNames.Of(typeof(TResult))} result: {_rules.WhyUndecided(result)}").ToException();
}
