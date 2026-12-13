namespace Halcyon.Application.Delivery.Observation.Stacking;

using Halcyon.Application.Delivery.Observation;

/// <summary>
/// One layer of the standard observer stack (a Strategy for how to wrap an observer): adds a single
/// concern around the observer beneath it. A layer knows what it adds but not where in the stack it
/// sits, so the order lives in <see cref="DeliveryObserverStack"/> alone.
/// </summary>
internal interface IDeliveryObserverLayer
{
    /// <summary>Wraps an observer with this layer's concern.</summary>
    /// <param name="inner">The observer beneath this layer.</param>
    /// <returns>An observer that tells <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IDeliveryObserver Wrap(IDeliveryObserver inner);
}
