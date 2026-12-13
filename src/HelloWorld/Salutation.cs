namespace HelloWorld;

/// <summary>
/// An immutable, valid opening word for a greeting ("Hello", "Howdy", ...).
/// Owns the knowledge of how to address a <see cref="Recipient"/>.
/// </summary>
public sealed record Salutation
{
    /// <summary>The validated opening word.</summary>
    private readonly NonBlankText _text;

    /// <summary>The default salutation, "Hello".</summary>
    public static Salutation Hello { get; } = new("Hello");

    /// <summary>Creates a salutation from the given word.</summary>
    /// <param name="text">The opening word; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty or only whitespace.</exception>
    public Salutation(string text) => _text = new NonBlankText(text);

    /// <summary>The opening word, trimmed and never blank.</summary>
    public string Text => _text.Value;

    /// <summary>Creates a greeting that opens with this salutation and addresses the recipient.</summary>
    /// <param name="recipient">Who is being greeted.</param>
    /// <returns>A <see cref="Greeting"/> made of this salutation and <paramref name="recipient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public Greeting AddressTo(Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return new Greeting(this, recipient);
    }

    /// <summary>Returns <see cref="Text"/>.</summary>
    public override string ToString() => Text;
}
