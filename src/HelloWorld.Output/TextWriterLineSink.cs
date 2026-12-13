namespace HelloWorld.Output;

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
        ArgumentNullException.ThrowIfNull(writer);
        _writer = writer;
    }

    /// <inheritdoc />
    public void WriteLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        _writer.WriteLine(line);
    }
}
