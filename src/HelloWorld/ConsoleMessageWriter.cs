namespace HelloWorld;

/// <summary>Writes messages as lines to a <see cref="TextWriter"/>.</summary>
public sealed class ConsoleMessageWriter : IMessageWriter
{
    private readonly TextWriter _output;

    public ConsoleMessageWriter(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    public void Write(string message) => _output.WriteLine(message);
}
