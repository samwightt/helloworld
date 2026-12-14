using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Deliverers.Decorators;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Deliverers.Stacking;

/// <summary>
/// The standard layers of the deliverer stack, one named instance per concern, so the stack is
/// assembled from vocabulary ("verify the receipt, then announce it") rather than from calls to each
/// decorator's constructor.
/// </summary>
internal static class DelivererLayers
{
    /// <summary>The layer that refuses a delivery started from inside a delivery.</summary>
    public static IDelivererLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant deliveries.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IDelivererLayer
    {
        /// <inheritdoc />
        public IGreetingDeliverer Wrap(IGreetingDeliverer inner, IDeliveryObserver observer)
        {
            if (observer is null)
            {
                throw new ArgumentNullException(nameof(observer), $"{TypeNames.Of(this)} cannot wrap a deliverer without an observer to tell.");
            }

            return NonReentrantGreetingDeliverer.Over(inner);
        }
    }

    /// <summary>The layer that refuses a missing greeting before anything beneath it has started.</summary>
    public static IDelivererLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing greetings.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IDelivererLayer
    {
        /// <inheritdoc />
        public IGreetingDeliverer Wrap(IGreetingDeliverer inner, IDeliveryObserver observer)
        {
            if (observer is null)
            {
                throw new ArgumentNullException(nameof(observer), $"{TypeNames.Of(this)} cannot wrap a deliverer without an observer to tell.");
            }

            return GuardedGreetingDeliverer.Over(inner);
        }
    }

    /// <summary>The layer that refuses a receipt that is missing or is for a different greeting.</summary>
    public static IDelivererLayer VerifiedReceipts { get; } = new VerifiedReceiptsLayer();

    /// <summary>The layer that tells the observer about every delivery that completes.</summary>
    public static IDelivererLayer Announced { get; } = new AnnouncedLayer();

    /// <summary>The layer that verifies receipts.</summary>
    private sealed class VerifiedReceiptsLayer() : Named("VerifiedReceipts"), IDelivererLayer
    {
        /// <inheritdoc />
        public IGreetingDeliverer Wrap(IGreetingDeliverer inner, IDeliveryObserver observer)
        {
            if (observer is null)
            {
                throw new ArgumentNullException(nameof(observer), $"{TypeNames.Of(this)} cannot wrap a deliverer without an observer to tell.");
            }

            return ReceiptCheckedDeliverer.Over(inner);
        }
    }

    /// <summary>The layer that announces deliveries.</summary>
    private sealed class AnnouncedLayer() : Named("Announced"), IDelivererLayer
    {
        /// <inheritdoc />
        public IGreetingDeliverer Wrap(IGreetingDeliverer inner, IDeliveryObserver observer) =>
            ObservedGreetingDeliverer.Over(inner, observer);
    }
}
