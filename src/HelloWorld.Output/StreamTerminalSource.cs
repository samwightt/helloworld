namespace HelloWorld.Output;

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

    /// <summary>Creates a source over streams.</summary>
    /// <param name="streams">The streams terminals write to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="streams"/> is <see langword="null"/>.</exception>
    private StreamTerminalSource(StreamPair streams)
    {
        ArgumentNullException.ThrowIfNull(streams);
        _streams = streams;
    }

    /// <summary>Creates a terminal source over a pair of streams.</summary>
    /// <param name="streams">The streams terminals write to.</param>
    /// <returns>A source whose terminals write to <paramref name="streams"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="streams"/> is <see langword="null"/>.</exception>
    public static StreamTerminalSource Over(StreamPair streams) => new(streams);

    /// <summary>Opens a terminal over this source's streams, with serialised sinks.</summary>
    /// <returns>A terminal whose output and error go to the streams.</returns>
    public Terminal Open() => _streams.ToTerminal();
}
