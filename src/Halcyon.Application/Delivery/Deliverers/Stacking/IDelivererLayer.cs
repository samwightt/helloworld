using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Deliverers.Stacking;

/// <summary>
/// One layer of the standard deliverer stack (a Strategy for how to wrap a deliverer): adds a single
/// concern around the deliverer beneath it. A layer is handed the observer the whole delivery
/// reports to, because some concerns (announcing) act on it, and it knows what it adds but not where
/// in the stack it sits, so the order lives in one place.
/// </summary>
internal interface IDelivererLayer
{
    /// <summary>Wraps a deliverer with this layer's concern.</summary>
    /// <param name="inner">The deliverer beneath this layer.</param>
    /// <param name="observer">Told about each delivery that completes.</param>
    /// <returns>A deliverer that delivers through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    IGreetingDeliverer Wrap(IGreetingDeliverer inner, IDeliveryObserver observer);
}
