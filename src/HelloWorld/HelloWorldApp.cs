namespace HelloWorld;

/// <summary>Greets a recipient using whichever greeter and writer it is given.</summary>
public sealed class HelloWorldApp : IApplication
{
    private readonly IGreeter _greeter;
    private readonly IGreetingWriter _writer;
    private readonly Recipient _recipient;

    public HelloWorldApp(IGreeter greeter, IGreetingWriter writer, Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(greeter);
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(recipient);
        _greeter = greeter;
        _writer = writer;
        _recipient = recipient;
    }

    public void Run() => _writer.Write(_greeter.Greet(_recipient));
}
