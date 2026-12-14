using Halcyon.Output.Sinks.Stacking;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Output.Formatting;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Formatting.Stacking;

using Halcyon.Output.Formatting.Decorators;

/// <summary>
/// Assembles the production layers around a text formatter, in one place, as
/// <see cref="LineSinkStack"/> does for sinks and <see cref="GreetingWriterStack"/> does for
/// writers: a formatter's text is checked and its input guarded (guard outermost, so a missing value never reaches it), so a formatter that returns nothing fails where
/// it happened rather than writing a missing line. Channels ask the stack for "a formatter, made
/// safe" instead of choosing decorators themselves, so a layer added later is added once.
/// </summary>
internal static class FormatterStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<ITextFormatterLayer> Layers =
        Chain<ITextFormatterLayer>.Of([TextFormatterLayers.Checked, TextFormatterLayers.Bounded, TextFormatterLayers.NonReentrant, TextFormatterLayers.Guarded])
            .ValidatorsInnermost(TextFormatterLayers.Checked, TextFormatterLayers.Bounded)
            .DistinctLayerTypes()
            .ArgumentGuardOutermost(TextFormatterLayers.Guarded);

    /// <summary>Wraps a formatter in the standard layers.</summary>
    /// <typeparam name="T">The type of value the formatter renders.</typeparam>
    /// <param name="formatter">The formatter to make safe.</param>
    /// <returns>A formatter that renders with <paramref name="formatter"/> and verifies the text it returns.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static ITextFormatter<T> Safe<T>(ITextFormatter<T> formatter) =>
        Layers.WrappedOnce<ITextFormatter<T>, GuardedTextFormatter<T>>(Argument.NotNull(formatter, typeof(FormatterStack)), static (inner, layer) => layer.Wrap(inner));
}
