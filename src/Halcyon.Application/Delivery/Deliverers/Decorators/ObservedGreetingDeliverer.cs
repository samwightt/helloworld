using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Observation.Stacking;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Deliverers.Decorators;

using Halcyon.Application.Delivery.Deliverers;

/// <summary>
/// Decorates an <see cref="IGreetingDeliverer"/> so an <see cref="IDeliveryObserver"/> is told
/// about each delivery once it has happened. Keeps "who hears about deliveries" out of the class
/// that delivers, which then only writes and issues receipts.
/// </summary>
internal sealed class ObservedGreetingDeliverer : GreetingDelivererDecorator
{
    /// <summary>Told about each delivery after it has happened.</summary>
    private readonly IDeliveryObserver _observer;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The deliverer to observe.</param>
    /// <param name="observer">Told about each delivery.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private ObservedGreetingDeliverer(IGreetingDeliverer inner, IDeliveryObserver observer) : base(inner)
    {
        _observer = DeliveryObserverStack.Safe(observer);
    }

    /// <summary>Wraps a deliverer so its deliveries are announced.</summary>
    /// <param name="deliverer">The deliverer to observe.</param>
    /// <param name="observer">Told about each delivery.</param>
    /// <returns>A deliverer that delivers through <paramref name="deliverer"/> and then tells <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ObservedGreetingDeliverer Over(IGreetingDeliverer deliverer, IDeliveryObserver observer) =>
        new(deliverer, observer);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">The wrapped deliverer issued no receipt, so there is nothing to announce.</exception>
    /// <exception cref="Exception">Whatever the observer throws propagates.</exception>
    protected override DeliveryReceipt Review(Greeting greeting, DeliveryReceipt? receipt)
    {
        if (receipt is null)
        {
            throw new ArgumentNullException(nameof(receipt), $"{TypeNames.Of(Inner)} issued no receipt for {greeting.Describe()}, so there is nothing to announce.");
        }

        return receipt.AnnouncedTo(_observer);
    }
}
