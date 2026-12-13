namespace HelloWorld;

/// <summary>Greets recipients using a configured <see cref="Salutation"/>.</summary>
public sealed class Greeter : IGreeter
{
    private readonly Salutation _salutation;

    public Greeter() : this(Salutation.Hello)
    {
    }

    public Greeter(Salutation salutation)
    {
        ArgumentNullException.ThrowIfNull(salutation);
        _salutation = salutation;
    }

    public Greeting Greet(Recipient recipient) => _salutation.AddressTo(recipient);
}
