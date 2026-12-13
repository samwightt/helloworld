namespace Halcyon.Output.Sinks;

/// <summary>An <see cref="ILineSink"/> that appends each line to a <see cref="TextWriter"/> (console, file, string, ...).</summary>
internal sealed class TextWriterLineSink : ILineSink
{
    /// <summary>The writer lines are appended to.</summary>
    private readonly TextWriter _writer;

    /// <summary>Creates a sink over the given text writer.</summary>
    /// <param name="writer">The destination for lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public TextWriterLineSink(TextWriter writer)
    {
        _writer = Argument.NotNull(writer);
    }

    /// <summary>
    /// Creates a sink over a text writer through a named factory, so composing code says what it
    /// is making ("a sink over this writer") instead of calling the constructor directly.
    /// </summary>
    /// <param name="writer">The destination for lines.</param>
    /// <returns>A sink that appends each line to <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static TextWriterLineSink Over(TextWriter writer) => new(writer);

    /// <summary>
    /// Wraps this sink so the underlying writer is flushed after every line. The sink owns the
    /// writer, so it, not the stack that assembles sinks, knows which writer has to be flushed and
    /// cannot be paired with a different one by mistake.
    /// </summary>
    /// <returns>A sink that writes through this one and then flushes this sink's writer.</returns>
    public FlushingLineSink Flushing() => FlushingLineSink.Over(this, _writer);

    /// <inheritdoc />
    public void WriteLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        _writer.WriteLine(line);
    }
}
