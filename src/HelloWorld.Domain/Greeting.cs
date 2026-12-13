namespace HelloWorld.Domain;

/// <summary>
/// An immutable greeting: a <see cref="Salutation"/> addressed to a <see cref="Recipient"/>.
/// It is pure domain data: how it is rendered as text is the job of an
/// output-layer greeting formatter, so presentation can vary independently.
/// As an <see cref="IGreetingSource"/> it is the simplest source there is: one that
/// always supplies itself, so no separate "fixed greeting" source class is needed.
/// </summary>
public sealed record Greeting : IGreetingSource
{
    /// <summary>The default greeting, "Hello" addressed to "World", owned by the domain rather than assembled by callers.</summary>
    public static Greeting HelloWorld { get; } = Salutation.Hello.Greet(Recipient.World);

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

    /// <summary>Supplies this greeting; a fixed greeting is its own source.</summary>
    /// <returns>This greeting, every time.</returns>
    public Greeting Next() => this;
}
