namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so lines are written one at a time: concurrent callers
/// can never interleave the pieces of two lines. A thread-safety Decorator, applied at the one
/// place the terminal's sinks are created, so nothing else needs to know whether a sink is shared.
/// </summary>
internal sealed class SynchronizedLineSink : LineSinkDecorator
{
    /// <summary>The inner sink's <c>WriteLine</c>, behind a gate held while a line is written, so writes are serialised.</summary>
    private readonly Action<string> _admit;

    /// <summary>Creates a decorator over the given sink.</summary>
    /// <param name="inner">The sink whose writes are serialised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public SynchronizedLineSink(ILineSink inner) : base(inner)
    {
        _admit = new ExclusiveGate().Admitting<string>(inner.WriteLine);
    }

    /// <summary>
    /// Wraps a sink so its writes are serialised, through a named factory like the other sink
    /// decorators have, so the sink stack says "synchronised over this sink" instead of calling the
    /// constructor.
    /// </summary>
    /// <param name="sink">The sink whose writes are serialised.</param>
    /// <returns>A sink that writes one line at a time to <paramref name="sink"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sink"/> is <see langword="null"/>.</exception>
    public static SynchronizedLineSink Over(ILineSink sink) => new(sink);

    /// <inheritdoc />
    protected override void Write(string line)
    {
        _admit(line);
    }
}
