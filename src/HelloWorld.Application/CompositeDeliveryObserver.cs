using HelloWorld.Domain;

namespace HelloWorld.Application;

/// <summary>
/// A delivery observer that tells several observers about each delivery, in order (the Composite
/// pattern), so a deliverer or command holds a single <see cref="IDeliveryObserver"/> however many
/// listeners there are.
/// </summary>
internal sealed class CompositeDeliveryObserver : IDeliveryObserver
{
    /// <summary>The observers told about each delivery, in order.</summary>
    private readonly Fanout<IDeliveryObserver> _observers;

    /// <summary>Creates a composite over a fanout of observers.</summary>
    /// <param name="observers">The observers to tell.</param>
    private CompositeDeliveryObserver(Fanout<IDeliveryObserver> observers)
    {
        _observers = observers;
    }

    /// <summary>Combines observers into one that tells each of them in order.</summary>
    /// <param name="observers">The observers to tell; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="observers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeDeliveryObserver Of(params IDeliveryObserver[] observers) => new(Fanout<IDeliveryObserver>.Of(observers));

    /// <summary>
    /// Adds an observer to the end of the composite, building it up one listener at a time, the same
    /// way the greeting writer and application observer composites are built up.
    /// </summary>
    /// <param name="observer">The observer to tell after the existing ones.</param>
    /// <returns>A new composite with <paramref name="observer"/> appended; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public CompositeDeliveryObserver Then(IDeliveryObserver observer) => new(_observers.Then(observer));

    /// <inheritdoc />
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Delivered(DeliveryReceipt receipt)
    {
        _observers.Each(receipt, static (observer, delivered) => observer.Delivered(delivered));
    }
}
