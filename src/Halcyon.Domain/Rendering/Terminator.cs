using Halcyon.Domain.Text;
namespace Halcyon.Domain.Rendering;

/// <summary>
/// The fixed text that ends a line (a value object). The counterpart of <see cref="Separator"/>:
/// a distinct type so the two roles cannot be exchanged, with the one operation that belongs to a
/// terminator, ending a piece of text, named for what it does. May legitimately be empty.
/// </summary>
internal sealed record Terminator
{
    /// <summary>Creates a terminator.</summary>
    /// <param name="text">The fixed text; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public Terminator(string text)
    {
        Text = SingleLineText.Require(text);
    }

    /// <summary>
    /// The terminator of the standard greeting: an exclamation mark. Named on the type it
    /// describes, so the default is defined with the terminator it is a terminator of.
    /// </summary>
    /// <returns>A terminator whose text is <c>"!"</c>.</returns>
    public static Terminator ExclamationMark() => new("!");

    /// <summary>The fixed text, possibly empty.</summary>
    public string Text { get; }

    /// <summary>Ends a piece of text with this terminator.</summary>
    /// <param name="text">The text to end.</param>
    /// <returns><paramref name="text"/> followed by this terminator.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public string End(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return string.Concat(text, Text);
    }

    /// <inheritdoc />
    public override string ToString() => Text;
}
