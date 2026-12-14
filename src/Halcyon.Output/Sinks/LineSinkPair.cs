using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Output.Failures;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;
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
        if (sinks is null)
        {
            throw Absence.Cannot("A pair of line sinks", "be made from", "pair of halves", nameof(sinks));
        }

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
        if (streams is null)
        {
            throw new ArgumentNullException(nameof(streams), "There are no streams to make a pair of line sinks over.");
        }

        var safe = LineSinkFactoryStack.Safe(sinks);
        ILineSink? output = null;
        return From(OutputErrorPair<ILineSink>.Build(side =>
        {
            var sink = SinkFor(side, streams, safe, output);
            output ??= sink;
            return sink;
        }));
    }

    /// <summary>Makes the sink for one side of a stream pair.</summary>
    /// <param name="side">Which side the sink is for.</param>
    /// <param name="streams">The streams behind the sinks.</param>
    /// <param name="sinks">Creates the sink over a stream.</param>
    /// <param name="output">The output sink if it has been made already, else <see langword="null"/>.</param>
    /// <returns>The sink for <paramref name="side"/>: made at once for the output, chosen by <see cref="ErrorSink"/> for the error.</returns>
    private static ILineSink SinkFor(StreamSide side, StreamPair streams, ILineSinkFactory sinks, ILineSink? output)
    {
        return side switch
        {
            StreamSide.Output => Made(side, streams, () => sinks.Create(streams.Half(side))),
            _ => ErrorSink(streams, sinks, output),
        };
    }

    /// <summary>Makes a sink, saying which half and streams it was for if that fails.</summary>
    /// <param name="side">Which half the sink is for.</param>
    /// <param name="streams">The streams behind the sinks.</param>
    /// <param name="make">Makes the sink.</param>
    /// <returns>What <paramref name="make"/> makes.</returns>
    /// <exception cref="SinkCreationException"><paramref name="make"/> failed with something other than a fatal failure.</exception>
    private static ILineSink Made(StreamSide side, StreamPair streams, Func<ILineSink> make)
    {
        try
        {
            return make();
        }
        catch (Exception failure) when (OutputFailure.Dresses<SinkCreationException>(failure))
        {
            throw new SinkCreationException(side, streams, failure);
        }
    }

    /// <summary>
    /// Chooses the error sink: when the error stream is the very same writer as the output stream
    /// (a redirect of both to one place, or one writer handed in for both) it is the output sink
    /// itself, so one gate guards that one writer and lines from the two sides cannot interleave
    /// mid-line; otherwise it is a sink made when something is first written to it.
    /// </summary>
    /// <param name="streams">The streams behind the sinks.</param>
    /// <param name="sinks">Creates the sink over a stream.</param>
    /// <param name="output">The output sink, already made.</param>
    /// <returns>The output sink for a shared stream, else a lazily made sink over the error stream.</returns>
    private static ILineSink ErrorSink(StreamPair streams, ILineSinkFactory sinks, ILineSink? output) =>
        streams.IsOneStream && output is not null
            ? output
            : LazyLineSink.Of(() => Made(StreamSide.Error, streams, () => sinks.Create(streams.Error)));

    /// <summary>Builds the terminal that writes to this pair.</summary>
    /// <returns>A terminal whose output and error are this pair's sinks.</returns>
    public Terminal ToTerminal() => Terminal.Over(this);
}
