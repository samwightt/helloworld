using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Sinks.Decorators.Gating;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so a write that triggers another write on the same sink (a
/// writer that logs through the sink it belongs to, say) fails fast with a clear message instead of
/// recursing until the stack overflows. Like the greeting writer's guard, it sits behind a
/// <see cref="SynchronizedLineSink"/>, whose gate admits one write at a time, so any overlap seen
/// here is genuine re-entry.
/// </summary>
internal sealed class NonReentrantLineSink : GatedLineSink
{
    /// <summary>The breach of writing again to a sink that is already writing.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("line sink", "to write", "writing a line");

    /// <summary>Creates a re-entrancy guard.</summary>
    /// <param name="inner">The sink to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantLineSink(ILineSink inner) : base(inner, ReentryGuard.Beneath(Reentered, Argument.NotNull(inner, typeof(NonReentrantLineSink))))
    {
    }

    /// <summary>Wraps a sink so re-entrant writes are refused.</summary>
    /// <param name="sink">The sink to guard.</param>
    /// <returns>A sink that writes to <paramref name="sink"/> but refuses nested writes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sink"/> is <see langword="null"/>.</exception>
    public static NonReentrantLineSink Over(ILineSink sink) => new(sink);
}
