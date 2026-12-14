using Halcyon.Application.Delivery.Observation.Decorators;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Delivery.Observation.Stacking;

using Halcyon.Application.Delivery.Observation;

/// <summary>
/// Assembles the production layers around a delivery observer, in one place, like the other stacks
/// of the delivery path: the standard layers are folded innermost first, so a missing receipt is
/// refused at the door whichever observers sit behind it. The announcing deliverer asks for "an
/// observer, made safe" instead of choosing decorators itself.
/// </summary>
internal static class DeliveryObserverStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IDeliveryObserverLayer> Layers =
        Chain<IDeliveryObserverLayer>.Of([DeliveryObserverLayers.OnceOnly, DeliveryObserverLayers.Guarded])
            .ArgumentGuardOutermost(DeliveryObserverLayers.Guarded);

    /// <summary>Wraps an observer in the standard layers.</summary>
    /// <param name="observer">The observer to make safe.</param>
    /// <returns>An observer that tells <paramref name="observer"/> only of receipts that exist.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static IDeliveryObserver Safe(IDeliveryObserver observer) =>
        Layers.WrappedOnce<IDeliveryObserver, GuardedDeliveryObserver>(Argument.NotNull(observer, typeof(DeliveryObserverStack)), static (inner, layer) => layer.Wrap(inner));
}
