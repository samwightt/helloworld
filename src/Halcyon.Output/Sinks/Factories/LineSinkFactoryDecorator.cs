using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Sinks.Factories;

/// <summary>
/// Base for factories that wrap another <see cref="ILineSinkFactory"/> and act on the sinks it
/// creates (the Decorator pattern joined to a Template Method). It holds and validates the wrapped
/// factory once, as the decorator bases for sinks, writers and commands do, rejects a missing text
/// writer before anything is created, creates through the wrapped factory, and hands the sink to
/// <see cref="Review"/>. A concrete decorator supplies only what it does with a created sink.
/// </summary>
internal abstract class LineSinkFactoryDecorator : Decorator<ILineSinkFactory>, ILineSinkFactory
{
    /// <summary>Stores the wrapped factory.</summary>
    /// <param name="inner">The factory being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected LineSinkFactoryDecorator(ILineSinkFactory inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped factory or <see cref="Review"/> throws propagates.</exception>
    public ILineSink Create(TextWriter writer)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer), $"{TypeNames.Of(this)} cannot create a sink without a writer to write to.");
        }

        return Review(Inner.Create(writer));
    }

    /// <summary>Acts on the sink the wrapped factory created.</summary>
    /// <param name="sink">What the wrapped factory returned, which may be missing if it broke its contract.</param>
    /// <returns>The sink to hand back to the caller.</returns>
    protected abstract ILineSink Review(ILineSink? sink);
}
