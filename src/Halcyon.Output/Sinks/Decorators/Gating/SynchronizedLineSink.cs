using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Output.Sinks.Decorators.Gating;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so lines are written one at a time: concurrent callers
/// can never interleave the pieces of two lines. A thread-safety Decorator, applied at the one
/// place the terminal's sinks are created, so nothing else needs to know whether a sink is shared.
/// </summary>
internal sealed class SynchronizedLineSink : GatedLineSink
{
    /// <summary>Creates a decorator over the given sink.</summary>
    /// <param name="inner">The sink whose writes are serialised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public SynchronizedLineSink(ILineSink inner) : base(inner, new ExclusiveGate("line sink"))
    {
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
}
