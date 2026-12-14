using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Sinks.Factories;

/// <summary>
/// Decorates an <see cref="ILineSinkFactory"/> so it refuses to create a sink while it is still
/// creating one. A factory whose construction asks the same factory for another sink (to wrap or
/// to fall back on) would otherwise recurse until the stack overflowed; with this layer the loop
/// is reported by name, and the shared <see cref="ReentryGuard"/> is released even when creating
/// fails.
/// </summary>
internal sealed class NonReentrantLineSinkFactory : Decorator<ILineSinkFactory>, ILineSinkFactory
{
    /// <summary>The breach of a sink requested from inside the creation of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("line sink factory", "to create a sink", "creating one");

    /// <summary>Refuses a creation started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantLineSinkFactory(ILineSinkFactory inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a factory so it cannot be re-entered.</summary>
    /// <param name="factory">The factory to guard.</param>
    /// <returns>A factory that creates one sink at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static NonReentrantLineSinkFactory Over(ILineSinkFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A sink is already being created.</exception>
    public ILineSink Create(TextWriter writer) =>
        _guard.Compute((Inner, writer), static state => state.Inner.Create(state.writer));
}
