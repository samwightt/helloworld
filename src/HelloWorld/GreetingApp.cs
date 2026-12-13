namespace HelloWorld;

/// <summary>Greets a configured recipient using whichever greeter and writer it is given.</summary>
public sealed class GreetingApp : IApplication
{
    private readonly IGreeter _greeter;
    private readonly IGreetingWriter _writer;
    private readonly Recipient _recipient;

    public GreetingApp(IGreeter greeter, IGreetingWriter writer, Recipient recipient)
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
