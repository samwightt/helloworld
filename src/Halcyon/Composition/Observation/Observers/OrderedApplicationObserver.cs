using Halcyon.Domain.Patterns.Concurrency.Flags;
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
    /// <summary>The breach of a run announced as finished without having started.</summary>
    /// <summary>Raised while a run is between its start and its finish.</summary>
    private readonly AtomicFlag _running = new();

    /// <summary>How many runs have been announced as starting and accepted.</summary>
    private int _started;

    /// <summary>How many runs have been announced as finished and accepted.</summary>
    private int _finished;

    /// <summary>How many announcements of starting the wrapped observer failed on.</summary>
    private int _failedStarts;

    /// <summary>The exit code the latest finished run ended with, or <see langword="null"/> before any run finished.</summary>
    private volatile ExitCode? _lastOutcome;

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
        if (!_running.TryRaise())
        {
            throw Breach.Of($"A run was announced as starting while the previous run had not finished. {Tally()}").ToException();
        }

        Interlocked.Increment(ref _started);
        try
        {
            Inner.Starting();
        }
        catch
        {
            Interlocked.Increment(ref _failedStarts);
            _running.Lower();
            throw;
        }
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">No run has started.</exception>
    public void Finished(ExitCode outcome)
    {
        if (!_running.IsRaised)
        {
            throw Breach.Of($"A run was announced as finished but it had not started. {Tally()}").ToException();
        }

        _running.Lower();
        Interlocked.Increment(ref _finished);
        _lastOutcome = outcome;
        Inner.Finished(outcome);
    }

    /// <summary>Says how many runs have been announced, for messages.</summary>
    /// <returns>"Runs started: 2, finished: 1." as counted so far, then " 1 could not be started." when the observer failed on a start, and when a run has finished, " The last one ended with 1 (failure)."</returns>
    private string Tally()
    {
        var tally = $"Runs started: {Volatile.Read(ref _started)}, finished: {Volatile.Read(ref _finished)}.";
        var failedStarts = Volatile.Read(ref _failedStarts);
        if (failedStarts > 0)
        {
            tally += $" {failedStarts} could not be started.";
        }

        var last = _lastOutcome;
        return last is null ? tally : $"{tally} The last one ended with {last.Describe()}.";
    }
}
