using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Requests;
namespace Halcyon.Application.Failures.Policies;

/// <summary>
/// Decorates an <see cref="IFailurePolicy"/> so a policy that breaks its contract by answering no
/// exit code fails at the policy, with a message naming the problem, instead of handing the entry
/// point a missing code at the moment the application is already failing. The same check the exit
/// code policies, sources and factories have, for the collaborator that decides what a failure means.
/// </summary>
internal sealed class CheckedFailurePolicy : Decorator<IFailurePolicy>, IFailurePolicy
{
    /// <summary>The breach of a policy that answers nothing.</summary>

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the failures handled and the empty answers, to say which one came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    private CheckedFailurePolicy(IFailurePolicy inner) : base(inner)
    {
    }

    /// <summary>Wraps a policy so the codes it answers are checked.</summary>
    /// <param name="policy">The policy to check.</param>
    /// <returns>A policy that answers with <paramref name="policy"/>'s code, or fails if it answers none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static CheckedFailurePolicy Over(IFailurePolicy policy) => new(policy);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped policy answered no code.</exception>
    public ExitCode Handle(Exception failure)
    {
        var request = _ledger.Begin();
        return Inner.Handle(failure) ?? throw NoCode(request).ToException();
    }

    /// <summary>Words the failure of a policy that answers no exit code, naming the policy chain and where to look.</summary>
    /// <returns>The breach naming the wrapped policy's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoCode(long request) =>
        Breach.Of($"The failure policy {Decorations.Describe(Inner)} answered no exit code. {Decorations.Blame(Inner, "answered nothing", "dropped the code")}{_ledger.Failed(request)}");
}
