using HelloWorld.Application;
using HelloWorld.Domain;

namespace HelloWorld.Composition;

/// <summary>
/// An observer that fans each notification out to several observers (the Composite pattern),
/// so a host can have any number of listeners while still holding a single
/// <see cref="IApplicationObserver"/>. Membership, copying and ordered iteration come from
/// <see cref="Fanout{T}"/>, shared with the other composites, so this class only says what each
/// member is told.
/// </summary>
internal sealed class CompositeApplicationObserver : IApplicationObserver
{
    /// <summary>The observers to notify, in the order they were given.</summary>
    private readonly Fanout<IApplicationObserver> _observers;

    /// <summary>Creates a composite over a fanout of observers.</summary>
    /// <param name="observers">The observers to notify.</param>
    private CompositeApplicationObserver(Fanout<IApplicationObserver> observers)
    {
        _observers = observers;
    }

    /// <summary>
    /// Combines observers into one that notifies each of them in order. Passing none gives an
    /// empty composite, which is a valid observer that tells nobody anything.
    /// </summary>
    /// <param name="observers">The observers to notify; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="observers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeApplicationObserver Of(params IApplicationObserver[] observers) =>
        new(Fanout<IApplicationObserver>.Of(observers));

    /// <summary>
    /// Adds an observer to the end of the composite, building it up one listener at a time, the
    /// same way the greeting writer composite is built up.
    /// </summary>
    /// <param name="observer">The observer to notify after the existing ones.</param>
    /// <returns>A new composite with <paramref name="observer"/> appended; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public CompositeApplicationObserver Then(IApplicationObserver observer) => new(_observers.Then(observer));

    /// <summary>Tells every observer, in order, that the application is about to run.</summary>
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Starting() => _observers.Each(observer => observer.Starting());

    /// <summary>Tells every observer, in order, how the application finished.</summary>
    /// <param name="outcome">The exit code the application returned.</param>
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Finished(ExitCode outcome) => _observers.Each(outcome, static (observer, code) => observer.Finished(code));
}
