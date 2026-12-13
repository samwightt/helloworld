using HelloWorld.Application;

namespace HelloWorld.Composition;

/// <summary>
/// An observer that fans each notification out to several observers (the Composite pattern),
/// so a host can have any number of listeners while still holding a single
/// <see cref="IApplicationObserver"/>.
/// </summary>
internal sealed class CompositeApplicationObserver : IApplicationObserver
{
    /// <summary>The observers to notify, in the order they were given.</summary>
    private readonly IApplicationObserver[] _observers;

    /// <summary>Creates a composite over the given observers.</summary>
    /// <param name="observers">The observers to notify; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    private CompositeApplicationObserver(IEnumerable<IApplicationObserver> observers)
    {
        _observers = Require.NoNulls(observers);
    }

    /// <summary>Combines observers into one that notifies each of them in order.</summary>
    /// <param name="observers">The observers to notify; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="observers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeApplicationObserver Of(params IApplicationObserver[] observers) => new(observers);

    /// <inheritdoc />
    public void Starting()
    {
        foreach (var observer in _observers)
        {
            observer.Starting();
        }
    }

    /// <inheritdoc />
    public void Finished(ExitCode outcome)
    {
        foreach (var observer in _observers)
        {
            observer.Finished(outcome);
        }
    }
}
