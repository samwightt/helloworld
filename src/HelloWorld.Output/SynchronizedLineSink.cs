namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so lines are written one at a time: concurrent callers
/// can never interleave the pieces of two lines. A thread-safety Decorator, applied at the one
/// place the terminal's sinks are created, so nothing else needs to know whether a sink is shared.
/// </summary>
internal sealed class SynchronizedLineSink : LineSinkDecorator
{
    /// <summary>Held while a line is written, so writes are serialised.</summary>
    private readonly ExclusiveGate _gate = new();

    /// <summary>Creates a decorator over the given sink.</summary>
    /// <param name="inner">The sink whose writes are serialised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public SynchronizedLineSink(ILineSink inner) : base(inner)
    {
    }

    /// <inheritdoc />
    protected override void Write(string line)
    {
        _gate.Admit(line, Inner.WriteLine);
    }
}
