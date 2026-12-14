using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Failures.Policies;

/// <summary>
/// Decorates an <see cref="IFailurePolicy"/> so a failure raised while a failure is being handled
/// is not handed to the same policy again from inside it. A policy that reports through a broken
/// stream fails, and whatever catches that may ask the policy to handle the new failure; without
/// this layer handling would recurse until the stack overflowed and the original failure would
/// be lost. With it the loop is named, and the shared <see cref="ReentryGuard"/> is released even
/// when handling fails.
/// </summary>
internal sealed class NonReentrantFailurePolicy : Decorator<IFailurePolicy>, IFailurePolicy
{
    /// <summary>The breach of a failure handled from inside the handling of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("failure policy", "to handle a failure", "handling one");

    /// <summary>Refuses a handling started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantFailurePolicy(IFailurePolicy inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a policy so it cannot be re-entered.</summary>
    /// <param name="policy">The policy to guard.</param>
    /// <returns>A policy that handles one failure at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static NonReentrantFailurePolicy Over(IFailurePolicy policy) => new(policy);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A failure is already being handled.</exception>
    public ExitCode Handle(Exception failure) =>
        _guard.Compute((Inner, failure), static state => state.Inner.Handle(state.failure));
}
