using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that puts spaces before each line another formatter produces (a Decorator).</summary>
internal sealed class IndentedGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter whose lines are indented.</summary>
    private readonly IGreetingFormatter _inner;

    /// <summary>The spaces put before each line.</summary>
    private readonly string _indent;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines are indented.</param>
    /// <param name="spaces">How many spaces go before each line; at least 1.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="spaces"/> is less than 1.</exception>
    public IndentedGreetingFormatter(IGreetingFormatter inner, int spaces)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner), "An indented formatter needs a formatter to indent.");
        if (spaces < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(spaces), spaces, "An indent is at least one space; use no decorator for none.");
        }

        _indent = new string(' ', spaces);
    }

    /// <summary>Formats the greeting with the inner formatter and indents the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner formatter's line with the spaces before it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value) => _indent + _inner.Format(value);
}
