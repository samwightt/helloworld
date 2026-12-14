using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Failures.Policies;

/// <summary>
/// Decorates an <see cref="IFailurePolicy"/> so a missing failure is refused before any policy
/// starts, as an <see cref="ArgumentNullException"/> naming the argument, whichever policy sits
/// behind it. Policies then state only what they decide, never whether a failure exists.
/// </summary>
internal sealed class GuardedFailurePolicy : Decorator<IFailurePolicy>, IFailurePolicy
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedFailurePolicy(IFailurePolicy inner) : base(inner)
    {
    }

    /// <summary>Wraps a policy so it is only asked about failures that exist.</summary>
    /// <param name="policy">The policy to guard.</param>
    /// <returns>A policy that hands <paramref name="policy"/> every failure that exists.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static GuardedFailurePolicy Over(IFailurePolicy policy) => new(policy);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public ExitCode Handle(Exception failure) => Inner.Handle(Argument.NotNull(failure));
}
