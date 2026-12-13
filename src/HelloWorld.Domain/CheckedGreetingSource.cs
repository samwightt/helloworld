namespace HelloWorld.Domain;

/// <summary>
/// Decorates an <see cref="IGreetingSource"/> so a source that breaks its contract by returning
/// no greeting fails loudly at the source, with a clear message, instead of surfacing later as a
/// null reference somewhere downstream.
/// </summary>
internal sealed class CheckedGreetingSource : GreetingSourceDecorator
{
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
        greeting ?? throw new InvalidOperationException("The greeting source returned no greeting.");
}
