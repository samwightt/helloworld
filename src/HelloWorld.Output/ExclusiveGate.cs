namespace HelloWorld.Output;

/// <summary>
/// A mutual-exclusion gate: work passed to <see cref="Run{TState}"/> runs one caller at a time.
/// Wraps the lock so the locking mechanism is named and replaceable and callers say what they
/// need ("run this exclusively") rather than how it is achieved.
/// </summary>
internal sealed class ExclusiveGate
{
    /// <summary>The monitor that serialises callers.</summary>
    private readonly object _lock = new();

    /// <summary>Runs an action while holding the gate.</summary>
    /// <typeparam name="TState">The type of the value handed to the action.</typeparam>
    /// <param name="state">The value handed to <paramref name="action"/>.</param>
    /// <param name="action">The work to run exclusively.</param>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="action"/> throws propagates, and the gate is released.</exception>
    public void Run<TState>(TState state, Action<TState> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        lock (_lock)
        {
            action(state);
        }
    }

    /// <summary>
    /// Runs an action on a value that must exist, while holding the gate. The common shape of what
    /// the synchronising decorators do (admit one greeting or line at a time), so each says "admit
    /// this value" and the rejection of a missing value, which is checked before waiting for the
    /// gate rather than after, is written once.
    /// </summary>
    /// <typeparam name="TValue">The type of value admitted.</typeparam>
    /// <param name="value">The value handed to <paramref name="action"/>.</param>
    /// <param name="action">The work to run exclusively on the value.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="action"/> throws propagates, and the gate is released.</exception>
    public void Admit<TValue>(TValue value, Action<TValue> action)
        where TValue : class
    {
        ArgumentNullException.ThrowIfNull(value);
        Run(value, action);
    }
}
