using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that frames each line another formatter produces, by a <see cref="LineFrame"/> (a Decorator).</summary>
internal sealed class FramedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines are framed.</summary>
    private readonly IGreetingFormatter _inner;

    /// <summary>What goes around each line.</summary>
    private readonly LineFrame _frame;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines are framed.</param>
    /// <param name="frame">What goes around each line.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FramedGreetingFormatter(IGreetingFormatter inner, LineFrame frame)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner), "A framed formatter needs a formatter to frame.");
        _frame = frame ?? throw new ArgumentNullException(nameof(frame), "A framed formatter needs a frame.");
    }

    /// <summary>Formats the greeting with the inner formatter and frames the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner formatter's line with the prefix before it and the suffix after it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value) => _frame.Surround(_inner.Format(value));
}
