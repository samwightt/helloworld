namespace HelloWorld.Application;

/// <summary>
/// Base for decorators of an <see cref="IApplication"/> (the Decorator pattern): holds the wrapped
/// application and validates it once, so concrete decorators declare only the behaviour they add
/// around <see cref="Inner"/> instead of each re-implementing storage and null checks.
/// </summary>
internal abstract class ApplicationDecorator : IApplication
{
    /// <summary>Wraps an application.</summary>
    /// <param name="inner">The application being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected ApplicationDecorator(IApplication inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        Inner = inner;
    }

    /// <summary>The application being decorated.</summary>
    protected IApplication Inner { get; }

    /// <inheritdoc />
    public abstract ExitCode Run();
}
