using Halcyon.Output.Terminals;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Terminals.Streams;

/// <summary>
/// Decorates an <see cref="IStreamSource"/> so a source that breaks its contract by supplying no
/// streams fails where it happened, with a clear message, instead of surfacing as a null reference
/// when a terminal is built from the streams. The stream-source counterpart of the checked terminal
/// sources, sinks and formatters.
/// </summary>
internal sealed class CheckedStreamSource : IStreamSource
{
    /// <summary>The breach of a source that supplies no streams.</summary>
    private static readonly Breach NoStreams = Breach.Of("The stream source supplied no streams.");

    /// <summary>The source whose streams are checked.</summary>
    private readonly IStreamSource _inner;

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The source to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedStreamSource(IStreamSource inner)
    {
        _inner = Argument.NotNull(inner);
    }

    /// <summary>Wraps a source so the streams it supplies are checked.</summary>
    /// <param name="source">The source to check.</param>
    /// <returns>A source that supplies <paramref name="source"/>'s streams, or fails if it supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static CheckedStreamSource Over(IStreamSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped source supplied no streams.</exception>
    public StreamPair Streams() => NoStreams.About(_inner).Unless(_inner.Streams());
}
