namespace HelloWorld;

/// <summary>Greets the world using whichever greeter and writer it is given.</summary>
public sealed class HelloWorldApp
{
    private const string DefaultRecipient = "World";

    private readonly IGreeter _greeter;
    private readonly IMessageWriter _writer;

    public HelloWorldApp(IGreeter greeter, IMessageWriter writer)
    {
        ArgumentNullException.ThrowIfNull(greeter);
        ArgumentNullException.ThrowIfNull(writer);
        _greeter = greeter;
        _writer = writer;
    }

    public void Run() => _writer.Write(_greeter.Greet(DefaultRecipient));
}
