using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Output.Writers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingWriter"/> so a delivery that triggers another delivery on the
/// same writer (a destination that writes back into the composite it belongs to, say) fails fast
/// with a clear message instead of recursing until the stack overflows. The check is not
/// thread-aware by design: it sits behind a <see cref="SynchronizedGreetingWriter"/>, whose gate
/// admits one delivery at a time, so any overlap seen here is genuine re-entry.
/// </summary>
internal sealed class NonReentrantGreetingWriter : GatedGreetingWriter
{
    /// <summary>The breach of delivering again on a writer that is already delivering.</summary>
    private static readonly Breach Reentered = Breach.Of("A greeting writer was re-entered while it was already delivering a greeting.");

    /// <summary>Creates a re-entrancy guard.</summary>
    /// <param name="inner">The writer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingWriter(IGreetingWriter inner) : base(inner, ReentryGuard.Beneath(Reentered, Argument.NotNull(inner, typeof(NonReentrantGreetingWriter))))
    {
    }

    /// <summary>Wraps a writer so re-entrant deliveries are refused.</summary>
    /// <param name="writer">The writer to guard.</param>
    /// <returns>A writer that delivers to <paramref name="writer"/> but refuses nested deliveries.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingWriter Over(IGreetingWriter writer) => new(writer);
}
