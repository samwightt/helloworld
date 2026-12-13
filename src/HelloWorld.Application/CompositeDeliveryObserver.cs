namespace HelloWorld.Application;

/// <summary>
/// A delivery observer that tells several observers about each delivery, in order (the Composite
/// pattern), so a deliverer or command holds a single <see cref="IDeliveryObserver"/> however many
/// listeners there are.
/// </summary>
internal sealed class CompositeDeliveryObserver : IDeliveryObserver
{
    /// <summary>The observers told about each delivery, in order.</summary>
    private readonly IDeliveryObserver[] _observers;

    /// <summary>Creates a composite over a copy of the given observers.</summary>
    /// <param name="observers">The observers to tell; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    private CompositeDeliveryObserver(IDeliveryObserver[] observers)
    {
        ArgumentNullException.ThrowIfNull(observers);
        if (Array.Exists(observers, observer => observer is null))
        {
            throw new ArgumentNullException(nameof(observers), "A sequence must not contain null elements.");
        }

        _observers = (IDeliveryObserver[])observers.Clone();
    }

    /// <summary>Combines observers into one that tells each of them in order.</summary>
    /// <param name="observers">The observers to tell; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="observers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeDeliveryObserver Of(params IDeliveryObserver[] observers) => new(observers);

    /// <inheritdoc />
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Delivered(DeliveryReceipt receipt)
    {
        foreach (var observer in _observers)
        {
            observer.Delivered(receipt);
        }
    }
}
