namespace HelloWorld;

/// <summary>Builds "Hello, {recipient}!" style greetings.</summary>
public sealed class Greeter : IGreeter
{
    private readonly string _salutation;

    public Greeter(string salutation = "Hello")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(salutation);
        _salutation = salutation;
    }

    public string Greet(Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return $"{_salutation}, {recipient}!";
    }
}
