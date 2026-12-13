using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>Writes each greeting, rendered by an <see cref="IGreetingFormatter"/>, as one line to an <see cref="ILineSink"/>.</summary>
internal sealed class TextGreetingWriter : IGreetingWriter
{
    /// <summary>The destination each greeting line is written to.</summary>
    private readonly ILineSink _output;

    /// <summary>Renders each greeting to the text that gets written.</summary>
    private readonly IGreetingFormatter _formatter;

    /// <summary>Creates a writer that sends greetings, rendered by <see cref="PlainGreetingFormatter"/>, to the given sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextGreetingWriter(ILineSink output) : this(output, new PlainGreetingFormatter())
    {
    }

    /// <summary>Creates a writer that sends formatted greetings to the given sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <param name="formatter">Renders each greeting to text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TextGreetingWriter(ILineSink output, IGreetingFormatter formatter)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(formatter);
        _output = output;
        _formatter = formatter;
    }

    /// <summary>Writes the formatted greeting followed by a line terminator.</summary>
    /// <param name="greeting">The greeting to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public void Write(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _output.WriteLine(_formatter.Format(greeting));
    }
}
