using HelloWorld.Output;

namespace HelloWorld.Domain;

/// <summary>
/// An immutable greeting: a <see cref="Salutation"/> addressed to a <see cref="Recipient"/>.
/// It is pure domain data: how it is rendered as text is the job of an
/// <see cref="IGreetingFormatter"/>, so presentation can vary independently.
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
}
