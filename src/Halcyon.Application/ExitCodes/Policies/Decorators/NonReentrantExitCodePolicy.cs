using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.ExitCodes.Policies.Decorators;

/// <summary>
/// Decorates an <see cref="IExitCodePolicy{TResult}"/> so it refuses to decide an exit code while
/// it is still deciding one. A policy whose rules ask the policy itself would otherwise recurse
/// until the stack overflowed; with this layer the loop is reported by name, and the shared
/// <see cref="ReentryGuard"/> is released even when deciding fails.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal sealed class NonReentrantExitCodePolicy<TResult> : Decorator<IExitCodePolicy<TResult>>, IExitCodePolicy<TResult>
{
    /// <summary>The breach of a code requested from inside a decision.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("exit code policy", "for a code", "deciding one");

    /// <summary>Refuses a decision started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantExitCodePolicy(IExitCodePolicy<TResult> inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a policy so it cannot be re-entered.</summary>
    /// <param name="policy">The policy to guard.</param>
    /// <returns>A policy that decides one code at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static NonReentrantExitCodePolicy<TResult> Over(IExitCodePolicy<TResult> policy) => new(policy);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A code is already being decided.</exception>
    public ExitCode CodeFor(TResult result) =>
        _guard.Compute((Inner, result), static state => state.Inner.CodeFor(state.result));
}
