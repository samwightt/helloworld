using Halcyon.Output.Terminals;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Output.Terminals.Streams.Decorators;

/// <summary>
/// Decorates an <see cref="IStreamSource"/> so a source that breaks its contract by supplying no
/// streams fails where it happened, with a clear message, instead of surfacing as a null reference
/// when a terminal is built from the streams. The stream-source counterpart of the checked terminal
/// sources, sinks and formatters.
/// </summary>
internal sealed class CheckedStreamSource : IStreamSource
{
    /// <summary>The breach of a source that supplies no streams.</summary>

    /// <summary>The source whose streams are checked.</summary>
    private readonly IStreamSource _inner;

    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The source to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedStreamSource(IStreamSource inner)
    {
        _inner = Argument.NotNull(inner, typeof(CheckedStreamSource));
    }

    /// <summary>Wraps a source so the streams it supplies are checked.</summary>
    /// <param name="source">The source to check.</param>
    /// <returns>A source that supplies <paramref name="source"/>'s streams, or fails if it supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static CheckedStreamSource Over(IStreamSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped source supplied no streams.</exception>
    public StreamPair Streams()
    {
        var request = _ledger.Begin();
        return _inner.Streams() ?? throw NoStreams(request).ToException();
    }

    /// <summary>Words the failure of a stream source that supplies nothing, naming the source chain and where to look.</summary>
    /// <returns>The breach naming the wrapped source's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoStreams(long request) =>
        Breach.Of($"The stream source {Decorations.Describe(_inner)} supplied no streams. {Decorations.Blame(_inner, "supplied nothing", "dropped the streams")}{_ledger.Failed(request)}");
}
