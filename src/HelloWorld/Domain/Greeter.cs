namespace HelloWorld.Domain;

/// <summary>Greets recipients using a configured <see cref="Salutation"/>.</summary>
public sealed class Greeter : IGreeter
{
    /// <summary>The opening word used for every greeting this greeter creates.</summary>
    private readonly Salutation _salutation;

    /// <summary>Creates a greeter that uses <see cref="Salutation.Hello"/>.</summary>
    public Greeter() : this(Salutation.Hello)
    {
    }

    /// <summary>Creates a greeter that opens every greeting with the given salutation.</summary>
    /// <param name="salutation">The opening word to use.</param>
    /// <exception cref="ArgumentNullException"><paramref name="salutation"/> is <see langword="null"/>.</exception>
    public Greeter(Salutation salutation)
    {
        ArgumentNullException.ThrowIfNull(salutation);
        _salutation = salutation;
    }

    /// <inheritdoc />
    public Greeting Greet(Recipient recipient) => _salutation.AddressTo(recipient);
}
