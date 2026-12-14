using Halcyon.Output.Formatting.Stacking;
using Halcyon.Output.Sinks.Stacking;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Sinks.Factories;

/// <summary>
/// Assembles the production layers around a line sink factory, in one place, as
/// <see cref="FormatterStack"/> does for formatters and <see cref="LineSinkStack"/> does for sinks:
/// today the factory's product is checked, so a factory that creates no sink fails where it
/// happened instead of leaving a terminal with a missing sink. Code that creates a terminal's sinks
/// asks the stack for "a factory, made safe" rather than choosing the decorator itself, so a layer
/// added later is added once.
/// </summary>
internal static class LineSinkFactoryStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<ILineSinkFactoryLayer> Layers =
        Chain<ILineSinkFactoryLayer>.Of([LineSinkFactoryLayers.Checked, LineSinkFactoryLayers.NonReentrant])
            .ValidatorInnermost(LineSinkFactoryLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(LineSinkFactoryLayers.NonReentrant);

    /// <summary>Wraps a sink factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates sinks with <paramref name="factory"/> and verifies each one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static ILineSinkFactory Safe(ILineSinkFactory factory) =>
        Layers.WrappedOnce<ILineSinkFactory, NonReentrantLineSinkFactory>(Argument.NotNull(factory, typeof(LineSinkFactoryStack)), static (inner, layer) => layer.Wrap(inner));
}
