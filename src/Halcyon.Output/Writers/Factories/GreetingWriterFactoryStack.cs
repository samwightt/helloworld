using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// Assembles the production layers around a greeting writer factory, in one place, like the other
/// stacks: the standard layers are folded innermost first. Terminals ask for "a factory, made safe"
/// instead of choosing decorators themselves.
/// </summary>
internal static class GreetingWriterFactoryStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingWriterFactoryLayer> Layers =
        Chain<IGreetingWriterFactoryLayer>.Of([GreetingWriterFactoryLayers.Checked, GreetingWriterFactoryLayers.NonReentrant])
            .ValidatorInnermost(GreetingWriterFactoryLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(GreetingWriterFactoryLayers.NonReentrant);

    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s writers and verifies each one exists.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static IGreetingWriterFactory Safe(IGreetingWriterFactory factory) =>
        Layers.WrappedOnce<IGreetingWriterFactory, NonReentrantGreetingWriterFactory>(Argument.NotNull(factory), static (inner, layer) => layer.Wrap(inner));
}
