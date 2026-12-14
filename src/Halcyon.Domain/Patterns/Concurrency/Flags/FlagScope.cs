namespace Halcyon.Domain.Patterns.Concurrency.Flags;

/// <summary>
/// The span during which a flag is raised (the Scope Guard / RAII idiom): created with the flag
/// already raised, and lowering it exactly once when disposed. <see cref="ScopedFlag"/> used to
/// raise and lower its flag by hand around each piece of work with a try/finally block; as an
/// object, the span has one job, lowering is guaranteed to happen at most once however often the
/// scope is disposed, and callers can hold it in a <c>using</c> statement.
/// </summary>
internal sealed class FlagScope : IDisposable
{
    /// <summary>Lowers the flag this scope raised.</summary>
    private readonly Action _lower;

    /// <summary>Raised the moment the scope is disposed, so only one caller ever lowers the flag, even if several race to dispose.</summary>
    private readonly AtomicFlag _closed = new();

    /// <summary>Creates a scope that will lower a flag that is already raised.</summary>
    /// <param name="lower">Lowers the flag.</param>
    /// <exception cref="ArgumentNullException"><paramref name="lower"/> is <see langword="null"/>.</exception>
    private FlagScope(Action lower) => _lower = Argument.NotNull(lower, typeof(FlagScope));

    /// <summary>Takes over a flag that is already raised, returning the scope that will lower it.</summary>
    /// <param name="lower">Lowers the flag; run once, when the scope is disposed.</param>
    /// <returns>A scope that owns the lowering of a flag its caller raised.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="lower"/> is <see langword="null"/>.</exception>
    public static FlagScope Adopting(Action lower)
    {
        Argument.NotNull(lower, typeof(FlagScope));
        return new FlagScope(lower);
    }

    /// <summary>Raises a flag and returns the scope that will lower it.</summary>
    /// <param name="raise">Raises the flag.</param>
    /// <param name="lower">Lowers the flag.</param>
    /// <returns>A scope during which the flag is raised, until it is disposed.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static FlagScope Raising(Action raise, Action lower)
    {
        Argument.NotNull(raise);
        var scope = new FlagScope(lower);
        raise();
        return scope;
    }

    /// <summary>Whether the flag is still raised by this scope.</summary>
    public bool IsOpen => !_closed.IsRaised;

    /// <summary>Lowers the flag, the first time only, even when disposals race.</summary>
    public void Dispose()
    {
        if (!_closed.TryRaise())
        {
            return;
        }

        _lower();
    }
}
