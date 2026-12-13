namespace HelloWorld.Domain;

/// <summary>
/// Base for sources that wrap another <see cref="IGreetingSource"/> and add behaviour around it
/// (the Decorator pattern). Holds and validates the wrapped source once, as the application and
/// line sink decorators do, so each concrete decorator supplies only what it adds.
/// </summary>
internal abstract class GreetingSourceDecorator : IGreetingSource
{
    /// <summary>Stores the wrapped source.</summary>
    /// <param name="inner">The source being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingSourceDecorator(IGreetingSource inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        Inner = inner;
    }

    /// <summary>The source being decorated.</summary>
    protected IGreetingSource Inner { get; }

    /// <inheritdoc />
    public abstract Greeting Next();
}
