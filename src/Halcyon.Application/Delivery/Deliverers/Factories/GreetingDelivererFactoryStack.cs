using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// Assembles the production layers around a factory, in one place, like the application's other
/// stacks: the standard layers are folded innermost first. The delivery assembler asks for "a factory, made safe" instead of choosing decorators itself.
/// </summary>
internal static class GreetingDelivererFactoryStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingDelivererFactoryLayer> Layers =
        Chain<IGreetingDelivererFactoryLayer>.Of([GreetingDelivererFactoryLayers.Checked, GreetingDelivererFactoryLayers.NonReentrant])
            .ValidatorInnermost(GreetingDelivererFactoryLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(GreetingDelivererFactoryLayers.NonReentrant);

    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates through <paramref name="factory"/> and verifies what it creates.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static IGreetingDelivererFactory Safe(IGreetingDelivererFactory factory) =>
        Layers.WrappedOnce<IGreetingDelivererFactory, NonReentrantGreetingDelivererFactory>(Argument.NotNull(factory, typeof(GreetingDelivererFactoryStack)), static (inner, layer) => layer.Wrap(inner));
}
