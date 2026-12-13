namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so lines are written one at a time: concurrent callers
/// can never interleave the pieces of two lines. A thread-safety Decorator, applied at the one
/// place the terminal's sinks are created, so nothing else needs to know whether a sink is shared.
/// </summary>
internal sealed class SynchronizedLineSink : ILineSink
{
    /// <summary>The sink that receives the lines.</summary>
    private readonly ILineSink _inner;

    /// <summary>Held while a line is written, so writes are serialised.</summary>
    private readonly object _gate = new();

    /// <summary>Creates a decorator over the given sink.</summary>
    /// <param name="inner">The sink whose writes are serialised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public SynchronizedLineSink(ILineSink inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>
    /// Creates a serialised sink straight over a text writer, the combination every terminal
    /// destination needs, so callers do not stack the two sink types by hand.
    /// </summary>
    /// <param name="writer">The writer lines are written to, one line at a time.</param>
    /// <returns>A synchronised sink over a <see cref="TextWriterLineSink"/> for <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static SynchronizedLineSink Over(TextWriter writer) => new(new TextWriterLineSink(writer));

    /// <inheritdoc />
    public void WriteLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        lock (_gate)
        {
            _inner.WriteLine(line);
        }
    }
}
