namespace HelloWorld;

/// <summary>Greets the world using whichever greeter and writer it is given.</summary>
public sealed class HelloWorldApp
{
    private readonly IGreeter _greeter;
    private readonly IGreetingWriter _writer;

    public HelloWorldApp(IGreeter greeter, IGreetingWriter writer)
    {
        ArgumentNullException.ThrowIfNull(greeter);
        ArgumentNullException.ThrowIfNull(writer);
        _greeter = greeter;
        _writer = writer;
    }

    public void Run() => _writer.Write(_greeter.Greet(Recipient.World));
}
