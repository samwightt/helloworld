namespace Halcyon.Domain.Patterns.Concurrency;

/// <summary>
/// A flag that is raised for exactly as long as some work runs and is always lowered afterwards,
/// even if the work throws. The "set, try, finally clear" dance that <see cref="ReentryGuard"/>
/// did by hand is written once here, so the guard only decides what a raised flag means (re-entry
/// is refused) and cannot forget to lower it. Its state is an <see cref="AtomicFlag"/>, so claiming it is safe even without a surrounding gate.
/// </summary>
internal sealed class ScopedFlag
{
    /// <summary>The atomic state the scope raises and lowers.</summary>
    private readonly AtomicFlag _flag = new();

    /// <summary>The value of <see cref="_holder"/> when nothing is running; no managed thread has this id.</summary>
    private const int NoHolder = 0;

    /// <summary>The managed id of the thread running the work that holds the flag, or <see cref="NoHolder"/>.</summary>
    private volatile int _holder = NoHolder;

    /// <summary>Whether work is running under this flag right now.</summary>
    public bool IsRaised => _flag.IsRaised;

    /// <summary>Runs work with the flag raised, lowering it again whatever happens.</summary>
    /// <typeparam name="TState">The type of the value handed to the work.</typeparam>
    /// <param name="state">The value handed to <paramref name="work"/>.</param>
    /// <param name="work">The work to run while the flag is raised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="work"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="work"/> throws propagates, after the flag is lowered.</exception>
    public void Hold<TState>(TState state, Action<TState> work)
    {
        if (work is null)
        {
            throw new ArgumentNullException(nameof(work), "A scoped flag cannot be held without the work to do while it is raised.");
        }

        using var scope = Raise();
        work(state);
    }

    /// <summary>Raises the flag and returns the scope that lowers it when disposed.</summary>
    /// <returns>The scope during which the flag is raised.</returns>
    public FlagScope Raise()
    {
        return _flag.Hold();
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
        if (work is null)
        {
            throw new ArgumentNullException(nameof(work), "A scoped flag cannot be tried without the work to do while it is raised.");
        }

        using var scope = TryRaise();
        if (scope is null)
        {
            return false;
        }

        _holder = Environment.CurrentManagedThreadId;
        try
        {
            work(state);
        }
        finally
        {
            _holder = NoHolder;
        }

        return true;
    }

    /// <summary>
    /// Says why a <see cref="TryHold"/> was refused, from the point of view of the thread that was refused.
    /// </summary>
    /// <returns>
    /// "It is being re-entered on the thread that is already running it." when the refused thread is the
    /// holder (a call loop), otherwise that it is in use by another thread, naming both threads when the holder is known (a concurrent caller).
    /// </returns>
    public string WhyRefused()
    {
        var holder = _holder;
        if (holder == Environment.CurrentManagedThreadId)
        {
            return "It is being re-entered on the thread that is already running it.";
        }

        return holder == NoHolder
            ? "It is in use by another thread."
            : $"It is in use by thread {holder}, and this is thread {Environment.CurrentManagedThreadId}.";
    }

    /// <summary>
    /// Raises the flag only if it is free. The check and the raising are one operation, so a caller
    /// holding a scope knows it, and nobody else, raised the flag; a refused attempt leaves the
    /// flag exactly as it was.
    /// </summary>
    /// <returns>The scope that lowers the flag when disposed, or <see langword="null"/> if the flag was already raised.</returns>
    public FlagScope? TryRaise()
    {
        return _flag.TryHold();
    }
}
