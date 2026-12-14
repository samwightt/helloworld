using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Rendering.Templates;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Rendering;

/// <summary>
/// What the separator and the terminator have in common: a short piece of fixed text printed as it
/// stands. It is kept one line long (a line break would split the greeting) and free of control
/// and invisible formatting characters (an escape or a bell in a greeting would be sent to the
/// terminal and acted on, and a right-to-left override would silently reorder what is shown). The two kinds stay different types, so a separator can never be
/// passed as a terminator, but they no longer repeat the same validation, conversion and printing members.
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
        Text = RequireShort(PrintableText.Require(SingleLineText.Require(text)));
    }

    /// <summary>The longest mark allowed; punctuation joins and ends a greeting, it is not a message of its own.</summary>
    public const int LongestMark = 32;

    /// <summary>Refuses text too long to be punctuation.</summary>
    /// <param name="text">The text to check.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="ArgumentException"><paramref name="text"/> is longer than <see cref="LongestMark"/>; the message says by how much.</exception>
    private static string RequireShort(string text)
    {
        var excess = TextRules.Measure(text) - LongestMark;
        return excess <= 0 ? text : throw new ArgumentException($"Punctuation is at most {LongestMark} characters long. This is {excess} too many.", nameof(text));
    }

    /// <summary>The fixed text.</summary>
    public string Text { get; }

    /// <summary>The template token that prints this mark.</summary>
    /// <returns>A literal token for <see cref="Text"/>.</returns>
    public ILineToken ToToken() => LineTokens.Literal(Text);

    /// <inheritdoc />
    public sealed override string ToString() => Text;
}
