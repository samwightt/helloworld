using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Sinks;

/// <summary>An <see cref="ILineSink"/> that appends each line to a <see cref="TextWriter"/> (console, file, string, ...).</summary>
internal sealed class TextWriterLineSink : ILineSink
{
    /// <summary>The writer lines are appended to.</summary>
    private readonly TextWriter _writer;

    /// <summary>How many lines have been written successfully; read and bumped with <see cref="Interlocked"/>.</summary>
    private long _written;

    /// <summary>How many lines have failed to write; read and bumped with <see cref="Interlocked"/>.</summary>
    private long _failed;

    /// <summary>Creates a sink over the given text writer.</summary>
    /// <param name="writer">The destination for lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public TextWriterLineSink(TextWriter writer)
    {
        _writer = Argument.NotNull(writer, typeof(TextWriterLineSink));
    }

    /// <summary>
    /// Creates a sink over a text writer through a named factory, so composing code says what it
    /// is making ("a sink over this writer") instead of calling the constructor directly.
    /// </summary>
    /// <param name="writer">The destination for lines.</param>
    /// <returns>A sink that appends each line to <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static TextWriterLineSink Over(TextWriter writer) => new(writer);

    /// <inheritdoc />
    /// <exception cref="LineWriteException">The writer failed with an <see cref="IOException"/>; the line and the writer are named and the original is the cause. Other exceptions (a disposed writer, say) are not wrapped.</exception>
    public void WriteLine(string line)
    {
        if (line is null)
        {
            throw Absence.Asked($"A sink over {TypeNames.Of(_writer)}", "to write", "line", nameof(line));
        }

        try
        {
            _writer.WriteLine(line);
            Interlocked.Increment(ref _written);
        }
        catch (Exception failure) when (LineWriteException.Explains(failure))
        {
            throw new LineWriteException(line, _writer, failure, Interlocked.Read(ref _written), Interlocked.Increment(ref _failed) - 1);
        }
    }
}
