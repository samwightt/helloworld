using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Sinks.Factories;

/// <summary>
/// Decorates an <see cref="ILineSinkFactory"/> so a factory that breaks its contract by creating
/// no sink fails at the factory, with a message naming the problem, instead of leaving a terminal
/// holding a missing sink that only fails when something is first written.
/// </summary>
internal sealed class CheckedLineSinkFactory : LineSinkFactoryDecorator
{
    /// <summary>The breach of a factory that creates nothing.</summary>

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedLineSinkFactory(ILineSinkFactory inner) : base(inner)
    {
    }

    /// <summary>Wraps a factory so the sinks it creates are checked.</summary>
    /// <param name="factory">The factory to check.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s sinks, or fails if it creates none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static CheckedLineSinkFactory Over(ILineSinkFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped factory created no sink.</exception>
    protected override ILineSink Review(ILineSink? sink) =>
        sink ?? throw NoSink().ToException();

    /// <summary>Words the failure of a factory that creates no sink, naming the factory chain and where to look.</summary>
    /// <returns>The breach naming the wrapped factory's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    private Breach NoSink() =>
        Breach.Of($"The line sink factory {Decorations.Describe(Inner)} created no sink. {Decorations.Blame(Inner, "created nothing", "dropped the sink")}");
}
