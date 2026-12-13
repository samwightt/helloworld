using HelloWorld.Domain;

namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IGreetingDeliverer"/> so an <see cref="IDeliveryObserver"/> is told
/// about each delivery once it has happened. Keeps "who hears about deliveries" out of the class
/// that delivers, which then only writes and issues receipts.
/// </summary>
internal sealed class ObservedGreetingDeliverer : IGreetingDeliverer
{
    /// <summary>The deliverer that does the delivering.</summary>
    private readonly IGreetingDeliverer _inner;

    /// <summary>Told about each delivery after it has happened.</summary>
    private readonly IDeliveryObserver _observer;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The deliverer to observe.</param>
    /// <param name="observer">Told about each delivery.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private ObservedGreetingDeliverer(IGreetingDeliverer inner, IDeliveryObserver observer)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(observer);
        _inner = inner;
        _observer = observer;
    }

    /// <summary>Wraps a deliverer so its deliveries are announced.</summary>
    /// <param name="deliverer">The deliverer to observe.</param>
    /// <param name="observer">Told about each delivery.</param>
    /// <returns>A deliverer that delivers through <paramref name="deliverer"/> and then tells <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ObservedGreetingDeliverer Over(IGreetingDeliverer deliverer, IDeliveryObserver observer) =>
        new(deliverer, observer);

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped deliverer throws propagates, and the observer is not told.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        var receipt = _inner.Deliver(greeting);
        _observer.Delivered(receipt);
        return receipt;
    }
}
