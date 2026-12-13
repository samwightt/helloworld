namespace Halcyon.Domain.Patterns.Concurrency;

/// <summary>
/// A mutual-exclusion gate: work passed to <see cref="Run{TState}"/> runs one caller at a time.
/// Wraps the lock so the locking mechanism is named and replaceable and callers say what they
/// need ("run this exclusively") rather than how it is achieved.
/// </summary>
internal sealed class ExclusiveGate : WorkGate
{
    /// <summary>The monitor that serialises callers.</summary>
    private readonly object _lock = new();

    /// <summary>Runs an action while holding the gate.</summary>
    /// <typeparam name="TState">The type of the value handed to the action.</typeparam>
    /// <param name="state">The value handed to <paramref name="action"/>.</param>
    /// <param name="action">The work to run exclusively.</param>
    /// <exception cref="Exception">Whatever <paramref name="action"/> throws propagates, and the gate is released.</exception>
    protected override void Execute<TState>(TState state, Action<TState> action)
    {
        lock (_lock)
        {
            action(state);
        }
    }
}
