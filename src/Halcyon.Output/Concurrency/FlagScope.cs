namespace Halcyon.Output.Concurrency;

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

    /// <summary>Whether the flag has been lowered already.</summary>
    private bool _lowered;

    /// <summary>Creates a scope that will lower a flag that is already raised.</summary>
    /// <param name="lower">Lowers the flag.</param>
    /// <exception cref="ArgumentNullException"><paramref name="lower"/> is <see langword="null"/>.</exception>
    private FlagScope(Action lower) => _lower = Argument.NotNull(lower);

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
    public bool IsOpen => !_lowered;

    /// <summary>Lowers the flag, the first time only.</summary>
    public void Dispose()
    {
        if (_lowered)
        {
            return;
        }

        _lowered = true;
        _lower();
    }
}
