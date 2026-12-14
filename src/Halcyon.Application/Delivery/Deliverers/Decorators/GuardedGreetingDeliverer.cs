using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Deliverers.Decorators;

using Halcyon.Application.Delivery.Deliverers;

/// <summary>
/// Decorates an <see cref="IGreetingDeliverer"/> so a missing greeting is refused at the outermost
/// door of the deliverer stack, before the receipt check, the writer or any observer has started.
/// The check used to be repeated by the decorator base and by the base deliverer, so where a null
/// greeting failed depended on the layers beneath; with the guard outside it fails the same way,
/// as the same <see cref="ArgumentNullException"/>, whatever is stacked underneath.
/// </summary>
internal sealed class GuardedGreetingDeliverer : Decorator<IGreetingDeliverer>, IGreetingDeliverer
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The deliverer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedGreetingDeliverer(IGreetingDeliverer inner) : base(inner)
    {
    }

    /// <summary>Wraps a deliverer so greetings are checked before it sees them.</summary>
    /// <param name="deliverer">The deliverer to guard.</param>
    /// <returns>A deliverer that refuses a missing greeting and otherwise delivers with <paramref name="deliverer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    public static GuardedGreetingDeliverer Over(IGreetingDeliverer deliverer) => new(deliverer);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), $"{TypeNames.Of(this)} was asked to deliver a missing greeting.");
        }

        return Inner.Deliver(greeting);
    }
}
