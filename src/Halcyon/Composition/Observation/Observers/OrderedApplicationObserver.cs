using Halcyon.Composition.Observation;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Composition.Observation.Observers;

/// <summary>
/// Decorates an <see cref="IApplicationObserver"/> so it is only ever told about a run in order: a
/// run starts, then it finishes, and a finish with no start (or a second start before the first
/// run finished) is refused by name instead of being passed to an observer that assumes the
/// order. It is a two-state machine (idle and running) held in an <see cref="AtomicFlag"/>, so
/// observers such as timers and audit logs can rely on "Starting, then Finished" without checking
/// it themselves.
/// </summary>
internal sealed class OrderedApplicationObserver : Decorator<IApplicationObserver>, IApplicationObserver
{
    /// <summary>The breach of a run announced as starting while another is still running.</summary>
    private static readonly Breach StartedTwice = Breach.Of("A run was announced as starting while the previous run had not finished.");

    /// <summary>The breach of a run announced as finished without having started.</summary>
    private static readonly Breach FinishedUnstarted = Breach.Of("A run was announced as finished but it had not started.");

    /// <summary>Raised while a run is between its start and its finish.</summary>
    private readonly AtomicFlag _running = new();

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The observer to protect.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private OrderedApplicationObserver(IApplicationObserver inner) : base(inner)
    {
    }

    /// <summary>Wraps an observer so it only hears about runs in order.</summary>
    /// <param name="observer">The observer to protect.</param>
    /// <returns>An observer that forwards a run's start and finish, in that order, and refuses anything else.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static OrderedApplicationObserver Over(IApplicationObserver observer) => new(observer);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The previous run has not finished.</exception>
    public void Starting()
    {
        StartedTwice.UnlessHolds(_running.TryRaise());
        try
        {
            Inner.Starting();
        }
        catch
        {
            _running.Lower();
            throw;
        }
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No run has started.</exception>
    public void Finished(ExitCode outcome)
    {
        FinishedUnstarted.UnlessHolds(_running.IsRaised);
        _running.Lower();
        Inner.Finished(outcome);
    }
}
