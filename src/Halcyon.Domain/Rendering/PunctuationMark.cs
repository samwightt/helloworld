using Halcyon.Domain.Rendering.Templates;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Rendering;

/// <summary>
/// What the separator and the terminator have in common: a short piece of fixed text printed as it
/// stands. It is kept one line long (a line break would split the greeting) and free of control
/// and invisible formatting characters (an escape or a bell in a greeting would be sent to the
/// terminal and acted on, and a right-to-left override would silently reorder what is shown). The two kinds stay different types, so a separator can never be passed as a
/// terminator, but they no longer repeat the same validation, conversion and printing members.
/// May legitimately be empty, unlike the non-blank values.
/// </summary>
internal abstract record PunctuationMark
{
    /// <summary>Creates a mark.</summary>
    /// <param name="text">The fixed text; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is over 32 characters, or contains a line break or another control or invisible formatting character; the message gives its code and position.</exception>
    protected PunctuationMark(string text)
    {
        Text = RequireShort(RequirePrintable(SingleLineText.Require(text)));
    }

    /// <summary>The longest mark allowed; punctuation joins and ends a greeting, it is not a message of its own.</summary>
    public const int LongestMark = 32;

    /// <summary>Refuses text too long to be punctuation.</summary>
    /// <param name="text">The text to check.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="ArgumentException"><paramref name="text"/> is longer than <see cref="LongestMark"/>; the message says by how much.</exception>
    private static string RequireShort(string text)
    {
        var excess = text.Length - LongestMark;
        return excess <= 0 ? text : throw new ArgumentException($"Punctuation is at most {LongestMark} characters long. This is {excess} too many.", nameof(text));
    }

    /// <summary>The fixed text.</summary>
    public string Text { get; }

    /// <summary>The template token that prints this mark.</summary>
    /// <returns>A literal token for <see cref="Text"/>.</returns>
    public ILineToken ToToken() => LineTokens.Literal(Text);

    /// <inheritdoc />
    public sealed override string ToString() => Text;

    /// <summary>Refuses control and invisible formatting characters, which a terminal would act on or hide instead of print.</summary>
    /// <param name="text">The text to check; already known to be one line.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="ArgumentException"><paramref name="text"/> has a control character such as an escape, or a formatting one such as a right-to-left override; the message gives its code and one-based position.</exception>
    private static string RequirePrintable(string text)
    {
        for (var at = 0; at < text.Length; at++)
        {
            if (IsUnprintable(text[at]))
            {
                throw new ArgumentException($"Punctuation cannot contain a control or invisible formatting character. Found U+{(int)text[at]:X4} at position {at + 1}.", nameof(text));
            }
        }

        return text;
    }

    /// <summary>Tells whether a character would be acted on or hidden by a terminal rather than shown.</summary>
    /// <param name="character">The character to judge.</param>
    /// <returns><see langword="true"/> for control characters and for the Unicode "format" category (zero-width and direction-changing marks).</returns>
    private static bool IsUnprintable(char character) =>
        char.IsControl(character) || char.GetUnicodeCategory(character) == System.Globalization.UnicodeCategory.Format;
}
