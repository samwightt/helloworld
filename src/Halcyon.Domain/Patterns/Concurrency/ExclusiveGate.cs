using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Concurrency;

/// <summary>
/// A mutual-exclusion gate: work passed to <see cref="Run{TState}"/> runs one caller at a time.
/// Wraps the lock so the locking mechanism is named and replaceable and callers say what they
/// need ("run this exclusively") rather than how it is achieved.
/// </summary>
internal sealed class ExclusiveGate : WorkGate
{
    /// <summary>How long a caller waits for the gate before it is told who is holding it.</summary>
    public static readonly TimeSpan DefaultPatience = TimeSpan.FromSeconds(30);

    /// <summary>The monitor that serialises callers.</summary>
    private readonly object _lock = new();

    /// <summary>How long a caller waits for the gate.</summary>
    private readonly TimeSpan _patience;

    /// <summary>Which thread is inside the gate, or <see langword="null"/> when none is; read by callers that are kept waiting.</summary>
    private volatile string? _holder;

    /// <summary>How many times the holding thread has entered the gate (it can re-enter); only touched while holding the lock.</summary>
    private int _depth;

    /// <summary>Creates a gate that makes callers wait <see cref="DefaultPatience"/>.</summary>
    public ExclusiveGate() : this(DefaultPatience)
    {
    }

    /// <summary>Creates a gate with its own patience.</summary>
    /// <param name="patience">How long a caller waits before it is refused, naming the holder.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="patience"/> is not positive.</exception>
    internal ExclusiveGate(TimeSpan patience)
    {
        Bounds.Positive(patience, "An exclusive gate's patience");
        _patience = patience;
    }

    /// <summary>Runs an action while holding the gate.</summary>
    /// <typeparam name="TState">The type of the value handed to the action.</typeparam>
    /// <param name="state">The value handed to <paramref name="action"/>.</param>
    /// <param name="action">The work to run exclusively.</param>
    /// <exception cref="InvalidOperationException">The gate stayed held for longer than the patience, which says who held it: a likely deadlock.</exception>
    /// <exception cref="Exception">Whatever <paramref name="action"/> throws propagates, and the gate is released.</exception>
    protected override void Execute<TState>(TState state, Action<TState> action)
    {
        if (!Monitor.TryEnter(_lock, _patience))
        {
            throw Breach.Of($"The gate could not be entered within {_patience.TotalSeconds:0.###} seconds; it is held by {_holder ?? "another thread"}. This is likely a deadlock.").ToException();
        }

        try
        {
            if (_depth++ == 0)
            {
                _holder = $"thread {Environment.CurrentManagedThreadId}";
            }

            action(state);
        }
        finally
        {
            if (--_depth == 0)
            {
                _holder = null;
            }

            Monitor.Exit(_lock);
        }
    }
}
