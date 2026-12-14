using Halcyon.Output.Sinks.Stacking;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Delivery.Deliverers.Stacking;

/// <summary>
/// Assembles the production deliverer in one place: the base deliverer that writes and issues a
/// receipt, checked so the receipt is for what was delivered, wrapped by the decorator that announces each delivery to observers. Which layers
/// exist and in what order is this class's whole job, so <see cref="DeliveryPlan"/> can stay a
/// description of a delivery and new layers (auditing, timing) are added here and nowhere else,
/// as <c>LineSinkStack</c> does for sinks.
/// </summary>
internal static class DelivererStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IDelivererLayer> Layers = Chain<IDelivererLayer>.Of(
    [
        DelivererLayers.VerifiedReceipts,
        DelivererLayers.Announced,
        DelivererLayers.NonReentrant,
        DelivererLayers.Guarded,
    ]);

    /// <summary>Builds the standard deliverer for a writer and an observer.</summary>
    /// <param name="writer">Writes each greeting.</param>
    /// <param name="observer">Told about each delivery after it is verified.</param>
    /// <returns>A deliverer that writes, verifies the receipt, then announces it.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IGreetingDeliverer For(IGreetingWriter writer, IDeliveryObserver observer)
    {
        Argument.NotNull(observer, typeof(DelivererStack));
        var plain = GreetingDeliverer.Writing(writer);
        return Layers.Wrapped<IGreetingDeliverer, IDeliveryObserver>(plain, observer, static (deliverer, layer, watcher) => layer.Wrap(deliverer, watcher));
    }
}
