using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Output.Sinks;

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
        LineSinkLayers.Flushing,
        LineSinkLayers.Synchronized,
    ]);

    /// <summary>Builds the standard sink stack over a text writer.</summary>
    /// <param name="writer">The writer lines are written to, one line at a time.</param>
    /// <returns>A synchronised sink over a flushing sink over a <see cref="TextWriterLineSink"/> for <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static ILineSink For(TextWriter writer)
    {
        ILineSink written = TextWriterLineSink.Over(Argument.NotNull(writer));
        return Layers.Fold(written, (sink, layer) => layer.Wrap(sink, writer));
    }
}
