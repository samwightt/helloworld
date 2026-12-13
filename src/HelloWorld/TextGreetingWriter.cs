namespace HelloWorld;

/// <summary>Writes greetings as lines to any <see cref="TextWriter"/> (console, file, string, ...).</summary>
public sealed class TextGreetingWriter : IGreetingWriter
{
    private readonly TextWriter _output;

    public TextGreetingWriter(TextWriter output)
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
