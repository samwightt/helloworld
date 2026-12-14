using Halcyon.Output.Sinks;
namespace Halcyon.Output.Sinks.Decorators;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so each line is flushed through to its destination as soon
/// as it is written, instead of waiting in a buffer. A line the program reports (a greeting, or a
/// failure message just before the process exits) is therefore never lost to buffering, whatever
/// kind of <see cref="TextWriter"/> sits underneath. The sink stays ignorant of buffering: it
/// only knows which writer to flush.
/// </summary>
internal sealed class FlushingLineSink : LineSinkDecorator
{
    /// <summary>The writer that is flushed after every line.</summary>
    private readonly TextWriter _writer;

    /// <summary>How many lines have been written and flushed successfully; read and bumped with <see cref="Interlocked"/>.</summary>
    private long _flushed;

    /// <summary>How many flushes have failed; read and bumped with <see cref="Interlocked"/>.</summary>
    private long _failed;

    /// <summary>Creates a flushing decorator.</summary>
    /// <param name="inner">The sink that writes the lines.</param>
    /// <param name="writer">The writer that <paramref name="inner"/> writes to, flushed after each line.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private FlushingLineSink(ILineSink inner, TextWriter writer) : base(inner)
    {
        _writer = Argument.NotNull(writer, typeof(FlushingLineSink));
    }

    /// <summary>Wraps a sink so its destination is flushed after every line.</summary>
    /// <param name="sink">The sink that writes the lines.</param>
    /// <param name="writer">The writer that <paramref name="sink"/> writes to.</param>
    /// <returns>A sink that writes through <paramref name="sink"/> and then flushes <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static FlushingLineSink Over(ILineSink sink, TextWriter writer) => new(sink, writer);

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped sink or the flush throws propagates; nothing is flushed if the write failed.</exception>
    protected override void Write(string line)
    {
        Inner.WriteLine(line);
        try
        {
            _writer.Flush();
            Interlocked.Increment(ref _flushed);
        }
        catch (Exception failure) when (LineWriteException.Explains(failure))
        {
            throw LineWriteException.WhileFlushing(line, _writer, failure, Interlocked.Read(ref _flushed), Interlocked.Increment(ref _failed) - 1);
        }
    }
}
