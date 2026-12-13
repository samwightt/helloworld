namespace HelloWorld;

/// <summary>Writes greetings as lines to a <see cref="TextWriter"/>.</summary>
public sealed class ConsoleGreetingWriter : IGreetingWriter
{
    private readonly TextWriter _output;

    public ConsoleGreetingWriter(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    public void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _output.WriteLine(greeting.Text);
    }
}
