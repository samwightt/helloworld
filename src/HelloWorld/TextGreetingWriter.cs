namespace HelloWorld;

/// <summary>Writes greetings as lines to any <see cref="TextWriter"/> (console, file, string, ...).</summary>
public sealed class TextGreetingWriter : IGreetingWriter
{
    /// <summary>The destination each greeting is written to.</summary>
    private readonly TextWriter _output;

    /// <summary>Creates a writer that sends greetings to the given text writer.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextGreetingWriter(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <summary>Writes the greeting's text followed by a line terminator.</summary>
    /// <param name="greeting">The greeting to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _output.WriteLine(greeting.Text);
    }
}
