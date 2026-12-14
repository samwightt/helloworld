using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Requests;
namespace Halcyon.Application.ExitCodes.Policies.Decorators;

/// <summary>
/// Decorates an <see cref="IExitCodePolicy{TResult}"/> so a policy that breaks its contract by
/// answering no exit code fails at the policy, with a message naming the problem, instead of
/// handing the entry point a missing code that only fails when the process tries to exit with it.
/// The same check the sources, formatters and factories have, for the one collaborator
/// of the command application that did not yet have it.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal sealed class CheckedExitCodePolicy<TResult> : ExitCodePolicyDecorator<TResult>
{
    /// <summary>The breach of a policy that answers nothing.</summary>

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    private CheckedExitCodePolicy(IExitCodePolicy<TResult> inner) : base(inner)
    {
    }

    /// <summary>Wraps a policy so the codes it answers are checked.</summary>
    /// <param name="policy">The policy to check.</param>
    /// <returns>A policy that answers with <paramref name="policy"/>'s code, or fails if it answers none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static CheckedExitCodePolicy<TResult> Over(IExitCodePolicy<TResult> policy) => new(policy);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped policy answered no code.</exception>
    protected override ExitCode Review(ExitCode? code)
    {
        var request = _ledger.Begin();
        return code ?? throw NoCode(request).ToException();
    }

    /// <summary>Words the failure of a policy that answers no exit code, naming the policy chain, the kind of result it judges and where to look.</summary>
    /// <returns>The breach naming the wrapped policy's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoCode(long request) =>
        Breach.Of($"The exit code policy {Decorations.Describe(Inner)} answered no exit code for a {TypeNames.Of(typeof(TResult))} result. {Decorations.Blame(Inner, "answered nothing", "dropped the code")}{_ledger.Failed(request)}");
}
