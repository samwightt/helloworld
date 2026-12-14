using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Sources.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingSource"/> so it refuses to be asked for a greeting while it is
/// still producing one. A source whose work reaches back to itself would otherwise recurse until
/// the stack overflowed; with this layer the loop is reported by name. It uses the shared
/// <see cref="ReentryGuard"/>, so the guard is released even when the source throws.
/// </summary>
internal sealed class NonReentrantGreetingSource : Decorator<IGreetingSource>, IGreetingSource
{
    /// <summary>The breach of a greeting requested from inside a request for a greeting.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("greeting source", "for a greeting", "producing one");

    /// <summary>Refuses a request made while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The source to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingSource(IGreetingSource inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a source so it cannot be re-entered.</summary>
    /// <param name="source">The source to guard.</param>
    /// <returns>A source that produces one greeting at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingSource Over(IGreetingSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A greeting is already being produced.</exception>
    public Greeting Next() => _guard.Compute(Inner, static source => source.Next());
}
