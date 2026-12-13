namespace HelloWorld;

/// <summary>
/// An immutable, valid opening word for a greeting ("Hello", "Howdy", ...).
/// Owns the knowledge of how to address a <see cref="Recipient"/>.
/// </summary>
public sealed record Salutation
{
    private readonly NonBlankText _text;

    public static Salutation Hello { get; } = new("Hello");

    public Salutation(string text) => _text = new NonBlankText(text);

    public string Text => _text.Value;

    public Greeting AddressTo(Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return new Greeting($"{Text}, {recipient}!");
    }

    public override string ToString() => Text;
}
