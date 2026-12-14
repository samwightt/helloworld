using Halcyon.Domain;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Writers.Decorators;

/// <summary>
/// Base for writers that wrap another <see cref="IGreetingWriter"/> and add behaviour around it
/// (the Decorator pattern). Holds and validates the wrapped writer once, as the decorator bases
/// for applications, line sinks, greeting sources and formatters do, so each concrete decorator
/// supplies only what it adds.
/// </summary>
internal abstract class GreetingWriterDecorator : Decorator<IGreetingWriter>, IGreetingWriter
{
    /// <summary>Stores the wrapped writer.</summary>
    /// <param name="inner">The writer being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingWriterDecorator(IGreetingWriter inner) : base(inner)
    {
    }

    /// <inheritdoc />
    public abstract void Write(Greeting greeting);
}
