using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Channels;
using Halcyon.Domain;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Formatting.Channels;

/// <summary>
/// The "format a greeting, then write it as one line" pipeline, specialised for greetings
/// (a Facade over <see cref="FormattedLineChannel{T}"/>). Greeting writers used to inherit the
/// generic pipeline from a base class only to say which value type it carried; holding a channel by
/// composition instead lets the writer be a plain class and puts the greeting-specific wiring
/// (which formatter role, which default layout) in one named place.
/// </summary>
internal sealed class GreetingLineChannel
{
    /// <summary>The generic pipeline that does the formatting and writing.</summary>
    private readonly FormattedLineChannel<Greeting> _channel;

    /// <summary>Creates a greeting channel around a generic channel.</summary>
    /// <param name="channel">The pipeline greetings are sent through.</param>
    /// <exception cref="ArgumentNullException"><paramref name="channel"/> is <see langword="null"/>.</exception>
    private GreetingLineChannel(FormattedLineChannel<Greeting> channel)
    {
        _channel = Argument.NotNull(channel, typeof(GreetingLineChannel));
    }

    /// <summary>Creates a channel that lays greetings out with the given formatter and writes them to a sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <param name="formatter">Renders each greeting to text.</param>
    /// <returns>A channel from greetings to lines on <paramref name="output"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static GreetingLineChannel Over(ILineSink output, IGreetingFormatter formatter) =>
        new(FormattedLineChannel<Greeting>.Over(output, formatter));

    /// <summary>Creates a channel that lays greetings out as <see cref="GreetingLayout.Classic"/> and writes them to a sink.</summary>
    /// <param name="output">The destination for greeting lines.</param>
    /// <returns>A channel from greetings to classic lines on <paramref name="output"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public static GreetingLineChannel Classic(ILineSink output) => Over(output, GreetingLayout.Classic);

    /// <summary>Lays a greeting out and writes it as one line.</summary>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the formatter or the sink throws propagates.</exception>
    public void Deliver(Greeting greeting) => _channel.Send(Argument.NotNull(greeting));
}
