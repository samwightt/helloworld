using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Deliverers.Decorators;

using Halcyon.Application.Delivery.Deliverers;

/// <summary>
/// Base for deliverers that wrap another <see cref="IGreetingDeliverer"/> and act on the receipt it
/// issues (the Decorator pattern joined to a Template Method). It holds and validates the wrapped
/// deliverer once, as the decorator bases for writers, sinks, sources and formatters do, rejects a
/// missing greeting, delivers through the wrapped deliverer, and hands the result to
/// <see cref="Review"/>. Each concrete decorator therefore supplies only what it does with a
/// receipt (check it, announce it), and the "deliver, then deal with the receipt" order is fixed
/// here so no decorator can get it wrong.
/// </summary>
internal abstract class GreetingDelivererDecorator : Decorator<IGreetingDeliverer>, IGreetingDeliverer
{
    /// <summary>Stores the wrapped deliverer.</summary>
    /// <param name="inner">The deliverer being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingDelivererDecorator(IGreetingDeliverer inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped deliverer or <see cref="Review"/> throws propagates.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), $"{TypeNames.Of(this)} was asked to deliver a missing greeting.");
        }

        return Review(greeting, Inner.Deliver(greeting));
    }

    /// <summary>Acts on the receipt the wrapped deliverer issued.</summary>
    /// <param name="greeting">The greeting that was delivered.</param>
    /// <param name="receipt">What the wrapped deliverer returned, which may be missing if it broke its contract.</param>
    /// <returns>The receipt to hand back to the caller: usually <paramref name="receipt"/>, known to be present.</returns>
    protected abstract DeliveryReceipt Review(Greeting greeting, DeliveryReceipt? receipt);
}
