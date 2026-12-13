using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>
/// Base for writers that wrap another <see cref="IGreetingWriter"/> and add behaviour around it
/// (the Decorator pattern). Holds and validates the wrapped writer once, as the decorator bases
/// for applications, line sinks, greeting sources and formatters do, so each concrete decorator
/// supplies only what it adds.
/// </summary>
internal abstract class GreetingWriterDecorator : IGreetingWriter
{
    /// <summary>Stores the wrapped writer.</summary>
    /// <param name="inner">The writer being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingWriterDecorator(IGreetingWriter inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        Inner = inner;
    }

    /// <summary>The writer being decorated.</summary>
    protected IGreetingWriter Inner { get; }

    /// <inheritdoc />
    public abstract void Write(Greeting greeting);
}
