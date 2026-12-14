using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Deliverers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingDeliverer"/> so it refuses to start a delivery while one is
/// already in progress on the same call chain. A writer or observer that calls back into the
/// deliverer it was called by would otherwise recurse until the stack overflowed; with this layer
/// the loop is reported by name. Built on the shared <see cref="ReentryGuard"/>, so the guard is
/// released even when the delivery fails.
/// </summary>
internal sealed class NonReentrantGreetingDeliverer : Decorator<IGreetingDeliverer>, IGreetingDeliverer
{
    /// <summary>The breach of a delivery started from inside a delivery.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("deliverer", "to deliver", "delivering");

    /// <summary>Refuses a delivery started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The deliverer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingDeliverer(IGreetingDeliverer inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a deliverer so it cannot be re-entered.</summary>
    /// <param name="deliverer">The deliverer to guard.</param>
    /// <returns>A deliverer that delivers one greeting at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingDeliverer Over(IGreetingDeliverer deliverer) => new(deliverer);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A delivery is already in progress.</exception>
    public DeliveryReceipt Deliver(Greeting greeting) =>
        _guard.Compute((Inner, greeting), static state => state.Inner.Deliver(state.greeting));
}
