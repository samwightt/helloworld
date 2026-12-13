namespace HelloWorld;

/// <summary>
/// An immutable greeting: a <see cref="Salutation"/> addressed to a <see cref="Recipient"/>.
/// It keeps its parts as objects and only renders them to text on demand, so
/// writers and other consumers can still reach the structure if they need it.
/// </summary>
public sealed record Greeting
{
    public Greeting(Salutation salutation, Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(salutation);
        ArgumentNullException.ThrowIfNull(recipient);
        Salutation = salutation;
        Recipient = recipient;
    }

    public Salutation Salutation { get; }

    public Recipient Recipient { get; }

    public string Text => $"{Salutation}, {Recipient}!";

    public override string ToString() => Text;
}
