using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Terminals.Streams.Decorators;

/// <summary>
/// Decorates an <see cref="IStreamSource"/> so it refuses to supply streams while it is still
/// supplying them. Opening the real standard streams is the first thing a run does; a source
/// that reaches back to itself while doing so would recurse until the stack overflowed, so the
/// loop is reported by name instead, and the shared <see cref="ReentryGuard"/> is released even
/// when supplying fails.
/// </summary>
internal sealed class NonReentrantStreamSource : Decorator<IStreamSource>, IStreamSource
{
    /// <summary>The breach of streams requested from inside a request for streams.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("stream source", "for streams", "supplying them");

    /// <summary>Refuses a request made while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The source to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantStreamSource(IStreamSource inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a source so it cannot be re-entered.</summary>
    /// <param name="source">The source to guard.</param>
    /// <returns>A source that supplies streams to one caller at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static NonReentrantStreamSource Over(IStreamSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">Streams are already being supplied.</exception>
    public StreamPair Streams() => _guard.Compute(Inner, static source => source.Streams());
}
