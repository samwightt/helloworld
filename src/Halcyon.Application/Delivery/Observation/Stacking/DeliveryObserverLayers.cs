using Halcyon.Application.Delivery.Observation.Decorators;
using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Application.Delivery.Observation.Stacking;

using Halcyon.Application.Delivery.Observation;

/// <summary>The standard layers of the observer stack, one named instance per concern.</summary>
internal static class DeliveryObserverLayers
{
    /// <summary>The layer that announces each receipt to an observer once.</summary>
    public static IDeliveryObserverLayer OnceOnly { get; } = new OnceOnlyLayer();

    /// <summary>The layer that refuses a repeated announcement.</summary>
    private sealed class OnceOnlyLayer() : Named("OnceOnly"), IDeliveryObserverLayer
    {
        /// <inheritdoc />
        public IDeliveryObserver Wrap(IDeliveryObserver inner) => OnceOnlyDeliveryObserver.Over(inner);
    }

    /// <summary>The layer that refuses a missing receipt before any observer is told.</summary>
    public static IDeliveryObserverLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing receipts.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IDeliveryObserverLayer
    {
        /// <inheritdoc />
        public IDeliveryObserver Wrap(IDeliveryObserver inner) => GuardedDeliveryObserver.Over(inner);
    }
}
