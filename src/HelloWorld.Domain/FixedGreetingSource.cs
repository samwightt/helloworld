namespace HelloWorld.Domain;

/// <summary>
/// An <see cref="IGreetingSource"/> that always supplies the same greeting. It plays the
/// "source" role explicitly, so callers that need a source do not have to rely on
/// <see cref="Greeting"/> itself being one, and the source role can later be swapped for a
/// different strategy (rotating, random, configured) without touching the value type.
/// </summary>
internal sealed class FixedGreetingSource : IGreetingSource
{
    /// <summary>The greeting supplied every time.</summary>
    private readonly Greeting _greeting;

    /// <summary>Creates a source over a greeting.</summary>
    /// <param name="greeting">The greeting to supply.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    private FixedGreetingSource(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _greeting = greeting;
    }

    /// <summary>Creates a source that always supplies the given greeting.</summary>
    /// <param name="greeting">The greeting to supply.</param>
    /// <returns>A source whose <see cref="Next"/> returns <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static FixedGreetingSource Of(Greeting greeting) => new(greeting);

    /// <inheritdoc />
    public Greeting Next() => _greeting;
}
