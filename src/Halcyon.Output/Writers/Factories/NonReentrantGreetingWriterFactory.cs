using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// Decorates an <see cref="IGreetingWriterFactory"/> so it refuses to create a writer while it is
/// still creating one. A factory that builds a writer by asking itself for another would
/// otherwise recurse until the stack overflowed; with this layer the loop is reported by name,
/// and the shared <see cref="ReentryGuard"/> is released even when creating fails.
/// </summary>
internal sealed class NonReentrantGreetingWriterFactory : Decorator<IGreetingWriterFactory>, IGreetingWriterFactory
{
    /// <summary>The breach of a writer requested from inside the creation of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("greeting writer factory", "to create a writer", "creating one");

    /// <summary>Refuses a creation started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingWriterFactory(IGreetingWriterFactory inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a factory so it cannot be re-entered.</summary>
    /// <param name="factory">The factory to guard.</param>
    /// <returns>A factory that creates one writer at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingWriterFactory Over(IGreetingWriterFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A writer is already being created.</exception>
    public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter) =>
        _guard.Compute((Inner, output, formatter), static state => state.Inner.Create(state.output, state.formatter));
}
