using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Decorates an <see cref="ILineSinkFactory"/> so a factory that breaks its contract by creating
/// no sink fails at the factory, with a message naming the problem, instead of leaving a terminal
/// holding a missing sink that only fails when something is first written.
/// </summary>
internal sealed class CheckedLineSinkFactory : ILineSinkFactory
{
    /// <summary>The breach of a factory that creates nothing.</summary>
    private static readonly Breach NoSink = Breach.Of("The line sink factory created no sink.");

    /// <summary>The factory whose sinks are checked.</summary>
    private readonly ILineSinkFactory _inner;

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedLineSinkFactory(ILineSinkFactory inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>Wraps a factory so the sinks it creates are checked.</summary>
    /// <param name="factory">The factory to check.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s sinks, or fails if it creates none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static CheckedLineSinkFactory Over(ILineSinkFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped factory created no sink.</exception>
    public ILineSink Create(TextWriter writer) =>
        NoSink.Unless(_inner.Create(writer));
}
