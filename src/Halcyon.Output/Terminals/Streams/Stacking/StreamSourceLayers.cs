using Halcyon.Output.Terminals.Streams.Decorators;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Terminals.Streams.Stacking;

/// <summary>The standard layers of the stream source stack, one named instance per concern.</summary>
internal static class StreamSourceLayers
{
    /// <summary>The layer that refuses to supply streams from inside a request for them.</summary>
    public static IStreamSourceLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant requests.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IStreamSourceLayer
    {
        /// <inheritdoc />
        public IStreamSource Wrap(IStreamSource inner) => NonReentrantStreamSource.Over(inner);
    }

    /// <summary>The layer that turns a source that opens no streams into a named failure.</summary>
    public static IStreamSourceLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks what the stream source produces.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IStreamSourceLayer
    {
        /// <inheritdoc />
        public IStreamSource Wrap(IStreamSource inner) => CheckedStreamSource.Over(inner);
    }

    /// <summary>The layer that makes threads take turns asking for streams.</summary>
    public static IStreamSourceLayer Synchronized { get; } = new SynchronizedLayer();

    /// <summary>The layer that serialises stream requests between threads.</summary>
    private sealed class SynchronizedLayer() : Named("Synchronized"), IStreamSourceLayer
    {
        /// <inheritdoc />
        public IStreamSource Wrap(IStreamSource inner) => SynchronizedStreamSource.Over(inner);
    }
}
