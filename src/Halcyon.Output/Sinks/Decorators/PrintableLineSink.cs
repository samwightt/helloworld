using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Sinks.Decorators;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so it only ever receives text that a terminal shows rather
/// than acts on. Values are already checked when they are built, but a line is assembled from
/// layouts, templates and punctuation as well, and the sink is the last place every line passes
/// before it is sent to the destination: an escape sequence or a right-to-left override that
/// reached it by any route would recolour, move or reorder the output of everything after it.
/// The companion of <see cref="SingleLineSink"/>.
/// </summary>
internal sealed class PrintableLineSink : LineSinkDecorator
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The sink that receives the verified line.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private PrintableLineSink(ILineSink inner) : base(inner)
    {
    }

    /// <summary>Wraps a sink so it refuses text with control or invisible formatting characters.</summary>
    /// <param name="sink">The sink to protect.</param>
    /// <returns>A sink that passes on printable lines only.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sink"/> is <see langword="null"/>.</exception>
    public static PrintableLineSink Over(ILineSink sink) => new(sink);

    /// <inheritdoc />
    /// <exception cref="ArgumentException">The line contains a control or invisible formatting character; the message gives its code and position.</exception>
    protected override void Write(string line) => Inner.WriteLine(PrintableText.Require(line, nameof(line)));
}
