using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Output.Sinks.Stacking;

/// <summary>
/// Assembles the production line sink for a text writer, in one place: the writer's lines are
/// written by a plain sink, flushed after each line, and serialised so concurrent callers never
/// interleave. Knowing the layers and their order (the flush must happen inside the lock, or a
/// flush could race a write on a writer that is not itself thread-safe) is this class's whole job,
/// which keeps each decorator ignorant of the others, as the greeting writer builder does for
/// the writer stack.
/// </summary>
internal static class LineSinkStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<ILineSinkLayer> Layers = Chain<ILineSinkLayer>.Of(
    [
        LineSinkLayers.SingleLine,
        LineSinkLayers.Printable,
        LineSinkLayers.Flushing,
        LineSinkLayers.NonReentrant,
        LineSinkLayers.Synchronized,
    ]).LockOutsideGuard(LineSinkLayers.Synchronized, LineSinkLayers.NonReentrant)
        .ValidatorsInnermost(LineSinkLayers.SingleLine, LineSinkLayers.Printable).DistinctLayerTypes();

    /// <summary>Builds the standard sink stack over a text writer.</summary>
    /// <param name="writer">The writer lines are written to, one line at a time.</param>
    /// <returns>A synchronised sink over a flushing sink over a <see cref="TextWriterLineSink"/> for <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static ILineSink For(TextWriter writer) => For(writer, Layers);

    /// <summary>Builds a sink stack over a text writer from the given layers, so the fold and its checks are one piece of code whichever layers it is given.</summary>
    /// <param name="writer">Where lines end up.</param>
    /// <param name="layers">The layers, innermost first.</param>
    /// <returns>The writer's sink with every layer applied.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A layer returned no sink; the message names the layer.</exception>
    internal static ILineSink For(TextWriter writer, Chain<ILineSinkLayer> layers)
    {
        ILineSink written = TextWriterLineSink.Over(Argument.NotNull(writer));
        return Argument.NotNull(layers).Wrapped(written, writer, static (sink, layer, destination) => layer.Wrap(sink, destination));
    }
}
