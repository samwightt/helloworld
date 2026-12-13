using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Output.Sinks;

/// <summary>
/// The two line sinks a process writes to, normal output and error output, created together
/// (a value object). Keeping them as one named pair stops the two sinks being swapped as
/// loose arguments and gives "make both sinks the same way" a single home.
/// </summary>
internal sealed record LineSinkPair
{
    /// <summary>Creates a pair from two existing sinks.</summary>
    /// <param name="output">Receives normal output.</param>
    /// <param name="error">Receives error output.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public LineSinkPair(ILineSink output, ILineSink error) : this(OutputErrorPair<ILineSink>.Of(output, error))
    {
    }

    /// <summary>The two sinks, held as the pairing that already validates them.</summary>
    private readonly OutputErrorPair<ILineSink> _sinks;

    /// <summary>Creates a pair around a ready-made pairing, the one place the sinks are stored.</summary>
    /// <param name="sinks">The output and error sinks.</param>
    private LineSinkPair(OutputErrorPair<ILineSink> sinks) => _sinks = sinks;

    /// <summary>Makes a line sink pair out of a generic output/error pairing of sinks.</summary>
    /// <param name="sinks">The output and error sinks.</param>
    /// <returns>A pair whose <see cref="Output"/> and <see cref="Error"/> are the pairing's halves.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sinks"/> is <see langword="null"/>.</exception>
    public static LineSinkPair From(OutputErrorPair<ILineSink> sinks)
    {
        ArgumentNullException.ThrowIfNull(sinks);
        return new LineSinkPair(sinks);
    }

    /// <summary>Receives normal output.</summary>
    public ILineSink Output => _sinks.Output;

    /// <summary>Receives error output.</summary>
    public ILineSink Error => _sinks.Error;

    /// <summary>Creates both sinks from a factory, output first.</summary>
    /// <param name="standardOutput">The writer behind the output sink.</param>
    /// <param name="standardError">The writer behind the error sink.</param>
    /// <param name="sinks">Creates the sink over each writer.</param>
    /// <returns>A pair of the sinks <paramref name="sinks"/> creates.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static LineSinkPair Create(TextWriter standardOutput, TextWriter standardError, ILineSinkFactory sinks)
    {
        return Create(new StreamPair(standardOutput, standardError), sinks);
    }

    /// <summary>
    /// Creates the sinks of a stream pair from a factory: the output sink at once and the error sink
    /// when something is first written to it, since most runs never fail and never need it.
    /// </summary>
    /// <param name="streams">The streams behind the sinks.</param>
    /// <param name="sinks">Creates the sink over each stream.</param>
    /// <returns>A pair of the sinks <paramref name="sinks"/> creates, the error one on demand.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static LineSinkPair Create(StreamPair streams, ILineSinkFactory sinks)
    {
        ArgumentNullException.ThrowIfNull(streams);
        var safe = LineSinkFactoryStack.Safe(sinks);
        var output = safe.Create(streams.Output);
        var error = LazyLineSink.Of(() => safe.Create(streams.Error));
        return From(OutputErrorPair<ILineSink>.Of(output, error));
    }

    /// <summary>Builds the terminal that writes to this pair.</summary>
    /// <returns>A terminal whose output and error are this pair's sinks.</returns>
    public Terminal ToTerminal() => Terminal.Over(this);
}
