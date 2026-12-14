using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Sinks.Decorators;

/// <summary>
/// Decorates an <see cref="ILineSink"/> so it only ever receives text that really is one line. A sink
/// writes a line and appends one terminator; a line that already contains a line break would reach the
/// destination as two lines (or a lone carriage return that overwrites the first on a terminal), and
/// every later line count, receipt and log would be wrong without anything failing. The check belongs
/// at the one place every line must pass, and it names the offending break and its position.
/// </summary>
internal sealed class SingleLineSink : LineSinkDecorator
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The sink that receives the verified line.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SingleLineSink(ILineSink inner) : base(inner)
    {
    }

    /// <summary>Wraps a sink so it refuses text containing a line break.</summary>
    /// <param name="sink">The sink to protect.</param>
    /// <returns>A sink that passes on single lines only.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sink"/> is <see langword="null"/>.</exception>
    public static SingleLineSink Over(ILineSink sink) => new(sink);

    /// <inheritdoc />
    /// <exception cref="ArgumentException">The line contains a carriage return or a line feed.</exception>
    protected override void Write(string line) => Inner.WriteLine(SingleLineText.Require(line, nameof(line)));
}
