using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that hands out several formatters in turn: the first greeting is written by the first, the second by the second, and so on, starting again after the last.</summary>
internal sealed class CyclingGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatters, in the order they are used.</summary>
    private readonly IReadOnlyList<IGreetingFormatter> formatters;

    /// <summary>How many greetings have been written so far.</summary>
    private int written;

    /// <summary>Creates the formatter.</summary>
    /// <param name="formatters">The formatters to hand out in turn; there must be at least one.</param>
    /// <exception cref="ArgumentNullException"><paramref name="formatters"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="formatters"/> is empty.</exception>
    public CyclingGreetingFormatter(IReadOnlyList<IGreetingFormatter> formatters)
    {
        this.formatters = Argument.NotNull(formatters, typeof(CyclingGreetingFormatter));
        if (formatters.Count == 0)
        {
            throw new ArgumentException("A cycle of formatters needs at least one formatter.", nameof(formatters));
        }
    }

    /// <summary>Writes the greeting with the next formatter in the cycle.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>The line the formatter whose turn it is writes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        Argument.NotNull(value, typeof(CyclingGreetingFormatter));
        var turn = (uint)(Interlocked.Increment(ref written) - 1);
        return formatters[(int)(turn % (uint)formatters.Count)].Format(value);
    }
}
