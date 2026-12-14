using Halcyon.Output.Formatting.Channels;
using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Writers;

/// <summary>Writes each greeting, rendered by an <see cref="IGreetingFormatter"/>, as one line to an <see cref="ILineSink"/>.</summary>
internal sealed class TextGreetingWriter : IGreetingWriter
{
    /// <summary>The pipeline that lays out each greeting and writes its line.</summary>
    private readonly GreetingLineChannel _channel;

    /// <summary>Creates a writer that sends greetings, rendered by <see cref="GreetingLayout.Classic"/>, to the given sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextGreetingWriter(ILineSink output) : this(GreetingLineChannel.Classic(output))
    {
    }

    /// <summary>Creates a writer that sends formatted greetings to the given sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <param name="formatter">Renders each greeting to text.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TextGreetingWriter(ILineSink output, IGreetingFormatter formatter) : this(GreetingLineChannel.Over(output, formatter))
    {
    }

    /// <summary>Creates a writer around a ready-made channel, the one place it is stored.</summary>
    /// <param name="channel">The pipeline greetings are delivered through.</param>
    /// <exception cref="ArgumentNullException"><paramref name="channel"/> is <see langword="null"/>.</exception>
    private TextGreetingWriter(GreetingLineChannel channel)
    {
        _channel = Argument.NotNull(channel, typeof(TextGreetingWriter));
    }

    /// <summary>Creates a writer that sends greetings, laid out by the given formatter, to a sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <param name="formatter">Renders each greeting to text.</param>
    /// <returns>A greeting writer over <paramref name="output"/> using <paramref name="formatter"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static TextGreetingWriter To(ILineSink output, IGreetingFormatter formatter) => new(output, formatter);

    /// <summary>Writes the formatted greeting followed by a line terminator.</summary>
    /// <param name="greeting">The greeting to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public void Write(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), "A TextGreetingWriter has nothing to write without a greeting.");
        }

        _channel.Deliver(greeting);
    }
}
