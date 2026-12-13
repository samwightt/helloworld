namespace HelloWorld.Domain;

/// <summary>A greeting source that always greets one fixed <see cref="Recipient"/> through an <see cref="IGreeter"/>.</summary>
internal sealed class RecipientGreetingSource : IGreetingSource
{
    /// <summary>Creates each greeting.</summary>
    private readonly IGreeter _greeter;

    /// <summary>The recipient every greeting is addressed to.</summary>
    private readonly Recipient _recipient;

    /// <summary>Creates a source that greets the given recipient with the given greeter.</summary>
    /// <param name="greeter">Creates the greetings.</param>
    /// <param name="recipient">Who every greeting is for.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public RecipientGreetingSource(IGreeter greeter, Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(greeter);
        ArgumentNullException.ThrowIfNull(recipient);
        _greeter = greeter;
        _recipient = recipient;
    }

    /// <inheritdoc />
    public Greeting Next() => _greeter.Greet(_recipient);
}
