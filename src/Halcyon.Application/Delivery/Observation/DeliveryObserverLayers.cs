namespace Halcyon.Application.Delivery.Observation;

/// <summary>The standard layers of the observer stack, one named instance per concern.</summary>
internal static class DeliveryObserverLayers
{
    /// <summary>The layer that refuses a missing receipt before any observer is told.</summary>
    public static IDeliveryObserverLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing receipts.</summary>
    private sealed class GuardedLayer : IDeliveryObserverLayer
    {
        /// <inheritdoc />
        public IDeliveryObserver Wrap(IDeliveryObserver inner) => GuardedDeliveryObserver.Over(inner);
    }
}
