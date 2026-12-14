using System.Globalization;

namespace Halcyon.Output.Formatting;

/// <summary>
/// How a line is placed within a width: a value (alignment plus width) that knows how to pad a line
/// and how to wrap a formatter so every line it formats is padded. Padding goes on the left only,
/// so no line ever ends in invisible trailing spaces; a line already as wide as the width is left alone.
/// </summary>
/// <param name="Kind">Where the line sits.</param>
/// <param name="Width">The width to place it in, in text elements (what a person sees as characters).</param>
/// <param name="Fill">The character that pads the line; a space unless the user picked another.</param>
public sealed record LineAlignment(GreetingAlignment Kind, int Width, char Fill = ' ')
{
    /// <summary>The most a width may be, so a typo cannot print a screenful of spaces.</summary>
    public const int MostWidth = 200;

    /// <summary>The width used when the user asks for an alignment but not a width.</summary>
    public const int DefaultWidth = 80;

    /// <summary>No alignment: lines are printed as laid out.</summary>
    public static LineAlignment None { get; } = new(GreetingAlignment.Left, DefaultWidth);

    /// <summary>Pads a line so it sits where this alignment puts it.</summary>
    /// <param name="line">The line to place.</param>
    /// <returns><paramref name="line"/> with <see cref="Fill"/> characters added on the left; unchanged when aligned left or already as wide as the width.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="line"/> is <see langword="null"/>.</exception>
    public string Place(string line)
    {
        if (line is null)
        {
            throw new ArgumentNullException(nameof(line), "There is no line to place.");
        }

        var spare = Width - new StringInfo(line).LengthInTextElements;
        var indent = Kind switch
        {
            GreetingAlignment.Center => spare / 2,
            GreetingAlignment.Right => spare,
            _ => 0,
        };

        return indent > 0 ? new string(Fill, indent) + line : line;
    }

    /// <summary>Wraps a formatter so its lines are placed by this alignment.</summary>
    /// <param name="formatter">The formatter whose lines are placed.</param>
    /// <returns>A formatter that pads <paramref name="formatter"/>'s lines; <paramref name="formatter"/> itself when aligned left, which changes nothing.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public IGreetingFormatter Apply(IGreetingFormatter formatter)
    {
        if (formatter is null)
        {
            throw new ArgumentNullException(nameof(formatter), "There is no formatter to align.");
        }

        return Kind == GreetingAlignment.Left ? formatter : new AlignedGreetingFormatter(formatter, this);
    }
}
