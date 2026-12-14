using Halcyon.Domain;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that cuts each line another formatter produces down to a number of visible characters, ending a cut line with an ellipsis (a Decorator).</summary>
internal sealed class ClippedGreetingFormatter : IGreetingFormatter
{
    /// <summary>What ends a line that was cut.</summary>
    public const string Ellipsis = "...";

    /// <summary>The formatter whose lines are clipped.</summary>
    private readonly IGreetingFormatter _inner;

    /// <summary>The most visible characters a line may have, the ellipsis included.</summary>
    private readonly int _limit;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The formatter whose lines are clipped.</param>
    /// <param name="limit">The most visible characters a line may have, the ellipsis included; at least the ellipsis's own length.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> leaves no room for the ellipsis.</exception>
    public ClippedGreetingFormatter(IGreetingFormatter inner, int limit)
    {
        _inner = Argument.NotNull(inner, typeof(ClippedGreetingFormatter));
        if (limit < Ellipsis.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(limit), limit, $"A clipped line needs room for its {Ellipsis.Length}-character ellipsis.");
        }

        _limit = limit;
    }

    /// <summary>Formats the greeting with the inner formatter and clips the line.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The inner formatter's line when it fits, otherwise its first characters followed by the ellipsis, <c>limit</c> visible characters in all.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        var line = _inner.Format(value);
        return TextExtent.Exceeds(line, _limit) ? TextExtent.Take(line, _limit - Ellipsis.Length) + Ellipsis : line;
    }
}
