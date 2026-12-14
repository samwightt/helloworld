using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Output.Terminals.Sources;

/// <summary>
/// A terminal source over a given pair of streams: the general case of
/// <see cref="ConsoleTerminalSource"/>, which is this over the console's streams. Opening a
/// terminal from streams (making synchronised sinks of them and pairing them up) is written once
/// here, so any pair of streams, a file or an in-memory writer as well as the console, can be a
/// terminal source without repeating it.
/// </summary>
internal sealed class StreamTerminalSource : ITerminalSource
{
    /// <summary>The streams every terminal this source opens writes to.</summary>
    private readonly StreamPair _streams;

    /// <summary>Makes the line sink over each stream; the choice of "how a stream becomes a sink" is the source's, not the pair's.</summary>
    private readonly ILineSinkFactory _sinks;

    /// <summary>Creates a source over streams.</summary>
    /// <param name="streams">The streams terminals write to.</param>
    /// <param name="sinks">Creates the line sink over each stream.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private StreamTerminalSource(StreamPair streams, ILineSinkFactory sinks)
    {
        _streams = Argument.NotNull(streams, typeof(StreamTerminalSource));
        _sinks = LineSinkFactoryStack.Safe(sinks);
    }

    /// <summary>Creates a terminal source over a pair of streams, with the production (serialised) sinks.</summary>
    /// <param name="streams">The streams terminals write to.</param>
    /// <returns>A source whose terminals write to <paramref name="streams"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="streams"/> is <see langword="null"/>.</exception>
    public static StreamTerminalSource Over(StreamPair streams) => Over(streams, SynchronizedLineSinkFactory.Instance);

    /// <summary>Creates a terminal source over a pair of streams whose sinks a given factory creates.</summary>
    /// <param name="streams">The streams terminals write to.</param>
    /// <param name="sinks">Creates the line sink over each stream.</param>
    /// <returns>A source whose terminals write to <paramref name="streams"/> through the sinks <paramref name="sinks"/> creates.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static StreamTerminalSource Over(StreamPair streams, ILineSinkFactory sinks) => new(streams, sinks);

    /// <summary>Opens a terminal over this source's streams, with the sinks this source's factory creates.</summary>
    /// <returns>A terminal whose output and error go to the streams.</returns>
    public Terminal Open() => _streams.ToTerminal(_sinks);
}
