using Halcyon.Output.Terminals.Streams.Decorators;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Terminals.Streams.Stacking;

/// <summary>
/// Assembles the production layers around a stream source, in one place, like the other stacks:
/// the standard layers are folded innermost first. Terminal sources ask for "a source, made safe" instead of choosing decorators itself.
/// </summary>
internal static class StreamSourceStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IStreamSourceLayer> Layers =
        Chain<IStreamSourceLayer>.Of([StreamSourceLayers.Checked, StreamSourceLayers.NonReentrant, StreamSourceLayers.Synchronized])
            .ValidatorInnermost(StreamSourceLayers.Checked)
            .DistinctLayerTypes()
            .LockOutsideGuard(StreamSourceLayers.Synchronized, StreamSourceLayers.NonReentrant);

    /// <summary>Wraps a stream source in the standard layers.</summary>
    /// <param name="source">The stream source to make safe.</param>
    /// <returns>A stream source that delegates to <paramref name="source"/> and verifies what it produces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static IStreamSource Safe(IStreamSource source) =>
        Layers.WrappedOnce<IStreamSource, SynchronizedStreamSource>(Argument.NotNull(source, typeof(StreamSourceStack)), static (inner, layer) => layer.Wrap(inner));
}
