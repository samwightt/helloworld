using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Channels;
using Halcyon.Output.Sinks;

namespace Halcyon.Output.Formatting.Channels;

/// <summary>
/// One line of text a formatter has produced and that is ready to be written (a value object).
/// Between "the formatter returned a string" and "the sink wrote it" the line had no identity: the
/// channel passed a bare string along. As a type of its own, the line is what a channel produces
/// and is the thing that knows how to put itself on a sink, so the channel only decides what to
/// format and where it goes.
/// </summary>
internal sealed record FormattedLine
{
    /// <summary>Creates a line from its text.</summary>
    /// <param name="text">The formatted text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    private FormattedLine(string text) => Text = Argument.NotNull(text, typeof(FormattedLine));

    /// <summary>The formatted text, without a line terminator.</summary>
    public string Text { get; }

    /// <summary>Makes a line from formatted text.</summary>
    /// <param name="text">The formatted text.</param>
    /// <returns>A line carrying <paramref name="text"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static FormattedLine Of(string text) => new(text);

    /// <summary>Writes the line to a sink.</summary>
    /// <param name="sink">Receives the line's text as one line of output.</param>
    /// <exception cref="ArgumentNullException"><paramref name="sink"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the sink throws propagates.</exception>
    public void WriteTo(ILineSink sink) => Argument.NotNull(sink).WriteLine(Text);

    /// <inheritdoc />
    public override string ToString() => Text;
}
