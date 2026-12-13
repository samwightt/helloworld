namespace Halcyon.Domain.Patterns.Concurrency;

/// <summary>
/// A boolean state whose changes are atomic (a small state object over an interlocked integer).
/// <see cref="ScopedFlag"/> used to keep a plain <see langword="bool"/> and test-then-set it in two
/// steps, which is only correct while some other lock keeps every caller out. The atomic operations
/// live here, so "claim the flag if nobody holds it" is one indivisible step that cannot be
/// misused by whoever composes it, and the flag stays correct whether or not a gate surrounds it.
/// </summary>
internal sealed class AtomicFlag
{
    /// <summary>The state while the flag is lowered.</summary>
    private const int Lowered = 0;

    /// <summary>The state while the flag is raised.</summary>
    private const int Raised = 1;

    /// <summary>The current state, only ever changed through <see cref="Interlocked"/>.</summary>
    private int _state = Lowered;

    /// <summary>Whether the flag is raised right now.</summary>
    public bool IsRaised => Volatile.Read(ref _state) == Raised;

    /// <summary>Raises the flag, whatever its state was.</summary>
    public void Raise() => Interlocked.Exchange(ref _state, Raised);

    /// <summary>Raises the flag only if it is lowered, as one indivisible step.</summary>
    /// <returns><see langword="true"/> if this call raised the flag; <see langword="false"/> if it was already raised and is left so.</returns>
    public bool TryRaise() => Interlocked.CompareExchange(ref _state, Raised, Lowered) == Lowered;

    /// <summary>Lowers the flag, whatever its state was.</summary>
    public void Lower() => Interlocked.Exchange(ref _state, Lowered);

    /// <summary>
    /// Raises the flag and returns the scope that lowers it, so a flag that is held for the length
    /// of some work knows how to hand out the scope that ends the hold.
    /// </summary>
    /// <returns>A scope during which the flag is raised, until it is disposed.</returns>
    public FlagScope Hold()
    {
        var scope = FlagScope.Raising(Raise, Lower);
        return scope;
    }

    /// <summary>
    /// Raises the flag and returns the scope that lowers it, but only if the flag was lowered: the
    /// claim and the scope are one operation, so no caller can claim the flag and forget to release it.
    /// </summary>
    /// <returns>The scope during which the flag is raised, or <see langword="null"/> if it was already raised (and is left so).</returns>
    public FlagScope? TryHold()
    {
        if (!TryRaise())
        {
            return null;
        }

        var scope = FlagScope.Raising(static () => { }, Lower);
        return scope;
    }
}
