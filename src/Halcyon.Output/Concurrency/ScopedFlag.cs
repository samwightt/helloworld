namespace Halcyon.Output.Concurrency;

/// <summary>
/// A flag that is raised for exactly as long as some work runs and is always lowered afterwards,
/// even if the work throws. The "set, try, finally clear" dance that <see cref="ReentryGuard"/>
/// did by hand is written once here, so the guard only decides what a raised flag means (re-entry
/// is refused) and cannot forget to lower it. Like the guard it serves, it is not thread-aware.
/// </summary>
internal sealed class ScopedFlag
{
    /// <summary>Whether the flag is currently raised.</summary>
    private bool _raised;

    /// <summary>Whether work is running under this flag right now.</summary>
    public bool IsRaised => _raised;

    /// <summary>Runs work with the flag raised, lowering it again whatever happens.</summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run while the flag is raised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, after the flag is lowered.</exception>
    public void Hold<TState>(TState state, Action<TState> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        using var scope = Raise();
        work(state);
    }

    /// <summary>Raises the flag and returns the scope that lowers it when disposed.</summary>
    /// <returns>The scope during which the flag is raised.</returns>
    public FlagScope Raise()
    {
        return FlagScope.Raising(() => _raised = true, () => _raised = false);
    }

    /// <summary>
    /// Runs work with the flag raised, but only if it is not raised already. The check and the
    /// raising are one operation, so a caller cannot test the flag and then forget to hold it, and
    /// a refused call leaves the flag exactly as it was.
    /// </summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run, if the flag is free.</param>
    /// <returns><see langword="true"/> if the work ran; <see langword="false"/> if the flag was already raised and nothing ran.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, after the flag is lowered.</exception>
    public bool TryHold<TState>(TState state, Action<TState> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        using var scope = TryRaise();
        if (scope is null)
        {
            return false;
        }

        work(state);
        return true;
    }

    /// <summary>
    /// Raises the flag only if it is free. The check and the raising are one operation, so a caller
    /// holding a scope knows it, and nobody else, raised the flag; a refused attempt leaves the
    /// flag exactly as it was.
    /// </summary>
    /// <returns>The scope that lowers the flag when disposed, or <see langword="null"/> if the flag was already raised.</returns>
    public FlagScope? TryRaise()
    {
        if (_raised)
        {
            return null;
        }

        return Raise();
    }
}
