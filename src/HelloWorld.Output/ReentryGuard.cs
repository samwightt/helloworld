using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Runs work that must not be started again while it is still running: a call made from inside the
/// work itself is refused with a named <see cref="Breach"/> instead of recursing until the stack
/// overflows. The flag, the refusal and the guaranteed release, which <see cref="NonReentrantGreetingWriter"/>
/// kept as a field and two private methods, are one object with one job, so any decorator that must
/// not be re-entered can use it. Like that writer, it is deliberately not thread-aware: put it behind
/// an <see cref="ExclusiveGate"/> so any overlap it sees is genuine re-entry.
/// </summary>
internal sealed class ReentryGuard
{
    /// <summary>How a refused re-entry is reported.</summary>
    private readonly Breach _reentered;

    /// <summary>Whether guarded work is currently running.</summary>
    private bool _running;

    /// <summary>Creates a guard that reports re-entry with the given breach.</summary>
    /// <param name="reentered">How a refused re-entry is reported.</param>
    /// <exception cref="ArgumentNullException"><paramref name="reentered"/> is <see langword="null"/>.</exception>
    private ReentryGuard(Breach reentered)
    {
        ArgumentNullException.ThrowIfNull(reentered);
        _reentered = reentered;
    }

    /// <summary>Makes a guard that refuses re-entry with the given breach.</summary>
    /// <param name="reentered">How a refused re-entry is reported.</param>
    /// <returns>A guard with no work running.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reentered"/> is <see langword="null"/>.</exception>
    public static ReentryGuard Reporting(Breach reentered) => new(reentered);

    /// <summary>Runs work on a value, refusing if guarded work is already running.</summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work that must not be re-entered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Guarded work is already running; the message is the guard's breach.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, and the guard can be used again.</exception>
    public void Run<TState>(TState state, Action<TState> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        _reentered.UnlessHolds(!_running);
        _running = true;
        try
        {
            work(state);
        }
        finally
        {
            _running = false;
        }
    }

    /// <summary>
    /// Runs work on a value that must exist, refusing if guarded work is already running. The
    /// counterpart of <see cref="ExclusiveGate.Admit{TValue}"/> for the re-entry rule, so a decorator
    /// that guards what it is given says "admit this value" and a missing value is rejected before
    /// the guard is consulted or marked as running.
    /// </summary>
    /// <typeparam name="TValue">The type of value admitted.</typeparam>
    /// <param name="value">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work that must not be re-entered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Guarded work is already running; the message is the guard's breach.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, and the guard can be used again.</exception>
    public void Admit<TValue>(TValue value, Action<TValue> work)
        where TValue : class
    {
        ArgumentNullException.ThrowIfNull(value);
        Run(value, work);
    }
}
