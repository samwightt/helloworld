namespace HelloWorld.Domain;

/// <summary>
/// A piece of fixed text that goes around or between the parts of a line (a value object): a
/// separator or a terminator. Unlike the non-blank values, an affix may legitimately be empty, so
/// it is its own type with its own rule (present, but anything goes) instead of a bare string
/// that could be confused with the text it punctuates.
/// </summary>
internal sealed record Affix
{
    /// <summary>Creates an affix.</summary>
    /// <param name="text">The fixed text; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public Affix(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        Text = text;
    }

    /// <summary>The fixed text, possibly empty.</summary>
    public string Text { get; }

    /// <summary>Puts this affix between two pieces of text.</summary>
    /// <param name="before">The text before the affix.</param>
    /// <param name="after">The text after the affix.</param>
    /// <returns><paramref name="before"/>, this affix, then <paramref name="after"/>.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public string Between(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        return string.Concat(before, Text, after);
    }

    /// <summary>Puts this affix after a piece of text.</summary>
    /// <param name="text">The text to follow.</param>
    /// <returns><paramref name="text"/> followed by this affix.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public string After(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return string.Concat(text, Text);
    }

    /// <inheritdoc />
    public override string ToString() => Text;
}
