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

    /// <summary>What the gate guards, named in its failures.</summary>
    private readonly string _subject;

    /// <summary>When the holding thread went in, as a <see cref="System.Diagnostics.Stopwatch"/> timestamp; read by callers that are kept waiting.</summary>
    private long _enteredAt;

    /// <summary>Creates a gate that makes callers wait <see cref="DefaultPatience"/>.</summary>
    public ExclusiveGate() : this("gate", DefaultPatience)
    {
    }

    /// <summary>Creates a gate that names what it guards in its failures.</summary>
    /// <param name="subject">What the gate guards, as it reads in "The ___ could not be entered" ("line sink").</param>
    /// <exception cref="ArgumentException"><paramref name="subject"/> is null, empty or only white space.</exception>
    public ExclusiveGate(string subject) : this(subject, DefaultPatience)
    {
    }

    /// <summary>Creates a gate with its own patience.</summary>
    /// <param name="patience">How long a caller waits before it is refused, naming the holder.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="patience"/> is not positive.</exception>
    internal ExclusiveGate(TimeSpan patience) : this("gate", patience)
    {
    }

    /// <summary>Creates a gate that names what it guards and has its own patience.</summary>
    /// <param name="subject">What the gate guards, as it reads in "The ___ could not be entered".</param>
    /// <param name="patience">How long a caller waits before it is refused, naming the holder.</param>
    /// <exception cref="ArgumentException"><paramref name="subject"/> is null, empty or only white space.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="patience"/> is not positive.</exception>
    internal ExclusiveGate(string subject, TimeSpan patience)
    {
        _subject = Presence.NotBlank(subject, "A gate's subject").Trim();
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
            throw Breach.Of($"The {_subject} could not be entered within {_patience.TotalSeconds:0.###} seconds; it is held by {_holder ?? "another thread"}{HeldFor()}. This is likely a deadlock.").ToException();
        }

        try
        {
            if (_depth++ == 0)
            {
                Volatile.Write(ref _enteredAt, System.Diagnostics.Stopwatch.GetTimestamp());
                _holder = CurrentThread();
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

    /// <summary>Says how long the current holder has been inside, to tell a slow caller from a stuck one.</summary>
    /// <returns>" for 12.3 seconds", or an empty string when the holder has just left.</returns>
    private string HeldFor()
    {
        var since = Volatile.Read(ref _enteredAt);
        return _holder is null || since == 0
            ? string.Empty
            : $" for {System.Diagnostics.Stopwatch.GetElapsedTime(since).TotalSeconds:0.###} seconds";
    }

    /// <summary>Names the calling thread for the message a kept-waiting caller gets.</summary>
    /// <returns>"thread 7", or "thread 7 (worker)" when the thread has been given a name.</returns>
    private static string CurrentThread()
    {
        var name = Thread.CurrentThread.Name;
        var id = Environment.CurrentManagedThreadId;
        return string.IsNullOrWhiteSpace(name) ? $"thread {id}" : $"thread {id} ({name.Trim()})";
    }
}
