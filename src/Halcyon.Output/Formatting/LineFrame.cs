namespace Halcyon.Output.Formatting;

/// <summary>
/// Text put before and after every line, such as a bullet or a quotation mark: a value that knows how
/// to wrap a formatter so each line it formats is framed. Either part may be empty, and a frame with
/// both parts empty changes nothing.
/// </summary>
/// <param name="Prefix">What goes before the line.</param>
/// <param name="Suffix">What goes after the line.</param>
public sealed record LineFrame(string Prefix, string Suffix)
{
    /// <summary>No frame: lines are printed as laid out.</summary>
    public static LineFrame None { get; } = new("", "");

    /// <summary>Whether the frame adds nothing to a line.</summary>
    public bool IsEmpty => Prefix.Length == 0 && Suffix.Length == 0;

    /// <summary>Puts the frame around a line.</summary>
    /// <param name="line">The line to frame.</param>
    /// <returns>The prefix, <paramref name="line"/>, then the suffix.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="line"/> is <see langword="null"/>.</exception>
    public string Surround(string line)
    {
        if (line is null)
        {
            throw new ArgumentNullException(nameof(line), "There is no line to frame.");
        }

        return Prefix + line + Suffix;
    }

    /// <summary>Wraps a formatter so its lines are framed.</summary>
    /// <param name="formatter">The formatter whose lines are framed.</param>
    /// <returns>A formatter that frames <paramref name="formatter"/>'s lines; <paramref name="formatter"/> itself when the frame is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public IGreetingFormatter Apply(IGreetingFormatter formatter)
    {
        if (formatter is null)
        {
            throw new ArgumentNullException(nameof(formatter), "There is no formatter to frame.");
        }

        return IsEmpty ? formatter : new FramedGreetingFormatter(formatter, this);
    }
}
