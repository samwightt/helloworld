namespace HelloWorld.Domain;

/// <summary>
/// Turns a <see cref="Greeting"/> into finished <see cref="GreetingText"/> using a given
/// <see cref="Punctuation"/>. Rendering used to be spread between the greeting (which handed over
/// its parts) and the punctuation (which joined them); the renderer is the one object that knows
/// how a greeting becomes a line, so a greeting stays plain data and punctuation stays plain
/// framing.
/// </summary>
internal sealed class GreetingRenderer
{
    /// <summary>The separator and terminator applied to every greeting rendered.</summary>
    private readonly Punctuation _punctuation;

    /// <summary>Creates a renderer around punctuation.</summary>
    /// <param name="punctuation">The separator and terminator to apply.</param>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    private GreetingRenderer(Punctuation punctuation)
    {
        ArgumentNullException.ThrowIfNull(punctuation);
        _punctuation = punctuation;
    }

    /// <summary>Creates a renderer that applies the given punctuation.</summary>
    /// <param name="punctuation">The separator and terminator to apply.</param>
    /// <returns>A renderer using <paramref name="punctuation"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    public static GreetingRenderer Using(Punctuation punctuation) => new(punctuation);

    /// <summary>Renders a greeting: its salutation, the separator, its recipient, then the terminator.</summary>
    /// <param name="greeting">The greeting to render.</param>
    /// <returns>The rendered line, e.g. <c>Hello, World!</c> for standard punctuation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The joined line is blank.</exception>
    public GreetingText Render(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        return _punctuation.Render(greeting.Salutation, greeting.Recipient);
    }
}
