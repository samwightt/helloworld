namespace Halcyon.Domain.Rendering;

/// <summary>
/// The fixed text that goes between the two pieces of a line (a value object). It used to share
/// one type with the terminator, so the two could be swapped without the compiler noticing; as its
/// own type a separator can only be used as one, and the operation that belongs to it, joining two
/// pieces, is named for what it does. May legitimately be empty, unlike the non-blank values.
/// </summary>
internal sealed record Separator
{
    /// <summary>Creates a separator.</summary>
    /// <param name="text">The fixed text; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public Separator(string text)
    {
        Text = Argument.NotNull(text);
    }

    /// <summary>
    /// The separator of the standard greeting: a comma and a space. Named on the type it
    /// describes, so the default is defined with the separator it is a separator of.
    /// </summary>
    /// <returns>A separator whose text is <c>", "</c>.</returns>
    public static Separator CommaSpace() => new(", ");

    /// <summary>The fixed text, possibly empty.</summary>
    public string Text { get; }

    /// <summary>Joins two pieces of text with this separator between them.</summary>
    /// <param name="before">The text before the separator.</param>
    /// <param name="after">The text after the separator.</param>
    /// <returns><paramref name="before"/>, this separator, then <paramref name="after"/>.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public string Join(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        return string.Concat(before, Text, after);
    }

    /// <summary>Joins the two pieces of a line with this separator between them.</summary>
    /// <param name="parts">The pieces to join.</param>
    /// <returns>The first piece, this separator, then the second piece.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parts"/> is <see langword="null"/>.</exception>
    public string Join(LineParts parts) => Argument.NotNull(parts).JoinedBy(this);

    /// <inheritdoc />
    public override string ToString() => Text;
}
