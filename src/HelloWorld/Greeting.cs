namespace HelloWorld;

/// <summary>
/// An immutable greeting: a <see cref="Salutation"/> addressed to a <see cref="Recipient"/>.
/// It keeps its parts as objects and only renders them to text on demand, so
/// writers and other consumers can still reach the structure if they need it.
/// </summary>
public sealed record Greeting
{
    /// <summary>Creates a greeting from its two parts.</summary>
    /// <param name="salutation">The opening word.</param>
    /// <param name="recipient">Who is being greeted.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="salutation"/> or <paramref name="recipient"/> is <see langword="null"/>.
    /// </exception>
    public Greeting(Salutation salutation, Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(salutation);
        ArgumentNullException.ThrowIfNull(recipient);
        Salutation = salutation;
        Recipient = recipient;
    }

    /// <summary>The opening word of the greeting.</summary>
    public Salutation Salutation { get; }

    /// <summary>The person or thing being greeted.</summary>
    public Recipient Recipient { get; }

    /// <summary>The greeting rendered as display text, e.g. <c>Hello, World!</c>.</summary>
    public string Text => $"{Salutation}, {Recipient}!";

    /// <summary>Returns <see cref="Text"/>.</summary>
    public override string ToString() => Text;
}
