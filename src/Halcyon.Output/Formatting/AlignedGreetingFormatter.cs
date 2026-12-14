using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that places each line another formatter produces, by a <see cref="LineAlignment"/> (a Decorator).</summary>
internal sealed class AlignedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines are placed.</summary>
    private readonly IGreetingFormatter _inner;

    /// <summary>Where each line goes.</summary>
    private readonly LineAlignment _alignment;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines are placed.</param>
    /// <param name="alignment">Where each line goes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public AlignedGreetingFormatter(IGreetingFormatter inner, LineAlignment alignment)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner), "An aligned formatter needs a formatter to align.");
        _alignment = alignment ?? throw new ArgumentNullException(nameof(alignment), "An aligned formatter needs an alignment.");
    }

    /// <summary>Formats the greeting with the inner formatter and places the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner formatter's line, padded on the left.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value) => _alignment.Place(_inner.Format(value));
}
