using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Terminals;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Output.Terminals.Streams;

/// <summary>
/// A pair of text streams, one for normal output and one for errors, as the operating system
/// hands them to a process. Owns the only reads of <see cref="Console.Out"/> and
/// <see cref="Console.Error"/>, so the rest of the output package deals in values rather than
/// a global, and the pair can be turned into a <see cref="Terminal"/> in one place.
/// </summary>
internal sealed class StreamPair
{
    /// <summary>Creates a pair from its two streams.</summary>
    /// <param name="output">The stream for normal output.</param>
    /// <param name="error">The stream for error output.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public StreamPair(TextWriter output, TextWriter error)
    {
        _streams = OutputErrorPair<TextWriter>.Of(output, error);
    }

    /// <summary>The two streams, held as the pairing that already validates them.</summary>
    private readonly OutputErrorPair<TextWriter> _streams;

    /// <summary>Converts both streams the same way, output first.</summary>
    /// <typeparam name="TResult">What each stream becomes.</typeparam>
    /// <param name="convert">Converts one stream.</param>
    /// <returns>The converted pair.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="convert"/> is <see langword="null"/>.</exception>
    public OutputErrorPair<TResult> Map<TResult>(Func<TextWriter, TResult> convert)
        where TResult : class => _streams.Map(convert);

    /// <summary>Whether output and error are the very same writer, so the two sides share one place to write.</summary>
    public bool IsOneStream => ReferenceEquals(Output, Error);

    /// <summary>Picks one of the two streams by side.</summary>
    /// <param name="side">Which stream to pick.</param>
    /// <returns>The output stream for <see cref="StreamSide.Output"/>, the error stream for <see cref="StreamSide.Error"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="side"/> is not a defined side.</exception>
    public TextWriter Half(StreamSide side) => _streams.Half(side);

    /// <summary>The stream for normal output.</summary>
    public TextWriter Output => _streams.Output;

    /// <summary>The stream for error output.</summary>
    public TextWriter Error => _streams.Error;

    /// <summary>Says what the pair holds, for messages.</summary>
    /// <returns>"one StreamWriter for output and error", or "output: StreamWriter, error: StringWriter".</returns>
    public string Describe() =>
        IsOneStream
            ? $"one {TypeNames.Of(Output)} for output and error"
            : $"output: {TypeNames.Of(Output)}, error: {TypeNames.Of(Error)}";

    /// <summary>Captures the process's current standard output and standard error.</summary>
    /// <returns>A pair over <see cref="Console.Out"/> and <see cref="Console.Error"/> as they are now.</returns>
    public static StreamPair Standard() => new(Console.Out, Console.Error);

    /// <summary>
    /// Wraps both streams in the production sinks, the lock-serialised ones, so the choice of
    /// "what a real process writes through" is named here once rather than at each call site.
    /// </summary>
    /// <returns>A pair of serialised sinks over <see cref="Output"/> and <see cref="Error"/>.</returns>
    public LineSinkPair ToSinks() => ToSinks(SynchronizedLineSinkFactory.Instance);

    /// <summary>Wraps both streams as line sinks of a terminal.</summary>
    /// <returns>A terminal writing to <see cref="Output"/> and <see cref="Error"/>.</returns>
    public Terminal ToTerminal() => ToSinks().ToTerminal();

    /// <summary>Wraps both streams as the line sinks a given factory creates.</summary>
    /// <param name="sinks">Creates the line sink over each stream.</param>
    /// <returns>A terminal writing to <see cref="Output"/> and <see cref="Error"/> through <paramref name="sinks"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sinks"/> is <see langword="null"/>.</exception>
    public Terminal ToTerminal(ILineSinkFactory sinks) => ToSinks(sinks).ToTerminal();

    /// <summary>Wraps both streams as a pair of line sinks, without yet making a terminal of them.</summary>
    /// <param name="sinks">Creates the line sink over each stream.</param>
    /// <returns>A pair whose output sink writes to <see cref="Output"/> and error sink to <see cref="Error"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sinks"/> is <see langword="null"/>.</exception>
    public LineSinkPair ToSinks(ILineSinkFactory sinks) => LineSinkPair.Create(this, sinks);

    /// <summary>
    /// Turns this pair into a terminal source, so "these streams, as somewhere terminals come from"
    /// is said by the streams themselves and callers need not know which source class stands for it.
    /// </summary>
    /// <returns>A source whose terminals write to this pair.</returns>
    public ITerminalSource AsSource() => StreamTerminalSource.Over(this);
}
