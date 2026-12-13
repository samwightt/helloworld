namespace Halcyon.Output.Terminals.Streams;

/// <summary>The standard layers of the stream source stack, one named instance per concern.</summary>
internal static class StreamSourceLayers
{
    /// <summary>The layer that turns a source that opens no streams into a named failure.</summary>
    public static IStreamSourceLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks what the stream source produces.</summary>
    private sealed class CheckedLayer : IStreamSourceLayer
    {
        /// <inheritdoc />
        public IStreamSource Wrap(IStreamSource inner) => CheckedStreamSource.Over(inner);
    }
}
