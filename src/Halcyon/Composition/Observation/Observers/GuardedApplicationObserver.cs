using Halcyon.Composition.Observation;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Composition.Observation.Observers;

/// <summary>
/// Decorates an <see cref="IApplicationObserver"/> so a missing outcome is refused before any
/// observer is told about it, with the same <see cref="ArgumentNullException"/> whichever observer
/// (or composite of observers) is behind it. Without it a composite would hand the missing exit
/// code to its first member and fail wherever that member dereferenced it, after earlier members had
/// already been told the application finished.
/// </summary>
internal sealed class GuardedApplicationObserver : Decorator<IApplicationObserver>, IApplicationObserver
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The observer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedApplicationObserver(IApplicationObserver inner) : base(inner)
    {
    }

    /// <summary>Wraps an observer so outcomes are checked before it sees them.</summary>
    /// <param name="observer">The observer to guard.</param>
    /// <returns>An observer that refuses a missing outcome and otherwise tells <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static GuardedApplicationObserver Over(IApplicationObserver observer) => new(observer);

    /// <inheritdoc />
    public void Starting() => Inner.Starting();

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="outcome"/> is <see langword="null"/>.</exception>
    public void Finished(ExitCode outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        Inner.Finished(outcome);
    }
}
