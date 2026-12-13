namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// One layer of the standard greeting deliverer factory stack (a Strategy for how to wrap a factory): adds a single
/// concern around the factory beneath it. A layer knows what it adds but not where in the stack it
/// sits, so the order lives in <see cref="GreetingDelivererFactoryStack"/> alone.
/// </summary>
internal interface IGreetingDelivererFactoryLayer
{
    /// <summary>Wraps a factory with this layer's concern.</summary>
    /// <param name="inner">The factory beneath this layer.</param>
    /// <returns>A factory that creates through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IGreetingDelivererFactory Wrap(IGreetingDelivererFactory inner);
}
