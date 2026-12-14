using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>
/// Assembles the production layers around a factory, in one place, like the application's other
/// stacks: the standard layers are folded innermost first. Delivery plans ask for "a factory, made safe" instead of choosing decorators themselves.
/// </summary>
internal static class DeliveryPipelineFactoryStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IDeliveryPipelineFactoryLayer> Layers =
        Chain<IDeliveryPipelineFactoryLayer>.Of([DeliveryPipelineFactoryLayers.Checked, DeliveryPipelineFactoryLayers.NonReentrant])
            .ValidatorInnermost(DeliveryPipelineFactoryLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(DeliveryPipelineFactoryLayers.NonReentrant);

    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates through <paramref name="factory"/> and verifies what it creates.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static IDeliveryPipelineFactory Safe(IDeliveryPipelineFactory factory) =>
        Layers.WrappedOnce<IDeliveryPipelineFactory, NonReentrantDeliveryPipelineFactory>(Argument.NotNull(factory, typeof(DeliveryPipelineFactoryStack)), static (inner, layer) => layer.Wrap(inner));
}
