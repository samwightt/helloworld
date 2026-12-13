namespace HelloWorld;

/// <summary>
/// An immutable, valid opening word for a greeting ("Hello", "Howdy", ...).
/// Owns the knowledge of how to address a <see cref="Recipient"/>.
/// </summary>
public sealed record Salutation
{
    public static Salutation Hello { get; } = new("Hello");

    public string Text { get; }

    public Salutation(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Text = text.Trim();
    }

    public Greeting AddressTo(Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return new Greeting($"{Text}, {recipient}!");
    }

    public override string ToString() => Text;
}
