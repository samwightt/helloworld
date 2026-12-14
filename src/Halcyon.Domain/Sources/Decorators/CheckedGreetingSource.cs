using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Sources.Decorators;

using Halcyon.Domain.Sources;

/// <summary>
/// Decorates an <see cref="IGreetingSource"/> so a source that breaks its contract by returning
/// no greeting fails loudly at the source, with a clear message, instead of surfacing later as a
/// null reference somewhere downstream.
/// </summary>
internal sealed class CheckedGreetingSource : GreetingSourceDecorator
{
    /// <summary>The breach of a source that supplies nothing.</summary>
    private static readonly Breach NoGreeting = Breach.Of("The greeting source returned no greeting.");

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The source to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedGreetingSource(IGreetingSource inner) : base(inner)
    {
    }

    /// <summary>Wraps a source so its greetings are checked.</summary>
    /// <param name="source">The source to check.</param>
    /// <returns>A source that supplies <paramref name="source"/>'s greetings, or fails if it supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static CheckedGreetingSource Over(IGreetingSource source) => new(source);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped source returned no greeting.</exception>
    protected override Greeting Review(Greeting? greeting) =>
        NoGreeting.About(Inner).Unless(greeting);
}
