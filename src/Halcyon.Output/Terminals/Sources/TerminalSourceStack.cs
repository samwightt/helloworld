using Halcyon.Output.Formatting.Stacking;
using Halcyon.Output.Sinks.Stacking;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Terminals.Sources;

/// <summary>
/// Assembles the production layers around a terminal source, in one place, like the other
/// "stack" classes of the output layer (<see cref="LineSinkStack"/>, <see cref="FormatterStack"/>,
/// <see cref="LineSinkFactoryStack"/>): the standard layers are folded innermost first, so a source
/// that opens no terminal fails where it happened. Every layer of the output side is chosen by a
/// stack, and each stack is an ordered chain of named layers.
/// </summary>
internal static class TerminalSourceStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<ITerminalSourceLayer> Layers =
        Chain<ITerminalSourceLayer>.Of([TerminalSourceLayers.Checked, TerminalSourceLayers.NonReentrant])
            .ValidatorInnermost(TerminalSourceLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(TerminalSourceLayers.NonReentrant);

    /// <summary>Wraps a terminal source in the standard layers.</summary>
    /// <param name="source">The source to make safe.</param>
    /// <returns>A source that opens terminals with <paramref name="source"/> and verifies each one.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static ITerminalSource Safe(ITerminalSource source) =>
        Layers.WrappedOnce<ITerminalSource, NonReentrantTerminalSource>(Argument.NotNull(source), static (inner, layer) => layer.Wrap(inner));
}
