using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>Writes each greeting, rendered by an <see cref="IGreetingFormatter"/>, as one line to an <see cref="ILineSink"/>.</summary>
internal sealed class TextGreetingWriter : FormattedLineWriter<Greeting>, IGreetingWriter
{
    /// <summary>Creates a writer that sends greetings, rendered by <see cref="GreetingLayout.Classic"/>, to the given sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextGreetingWriter(ILineSink output) : this(output, GreetingLayout.Classic)
    {
    }

    /// <summary>Creates a writer that sends formatted greetings to the given sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <param name="formatter">Renders each greeting to text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TextGreetingWriter(ILineSink output, IGreetingFormatter formatter) : base(output, formatter)
    {
    }

    /// <summary>Writes the formatted greeting followed by a line terminator.</summary>
    /// <param name="greeting">The greeting to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public void Write(Greeting greeting) => WriteFormatted(greeting);
}
