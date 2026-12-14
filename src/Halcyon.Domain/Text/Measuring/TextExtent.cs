using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text.Lines;

namespace Halcyon.Domain.Text.Measuring;

/// <summary>
/// Measures text the way a reader counts it, in visible characters, and explains how a text overshoots a
/// limit. It used to live inside <see cref="Rules.TextRules"/>, but three callers that are not rules at all
/// (the line check, the formatter that bounds a line, and the length rule) all needed it, and every one
/// repeated the same "cheap length first, then measure" test.
/// </summary>
internal static class TextExtent
{
    /// <summary>
    /// Measures text the way a reader counts it: in visible characters (Unicode text elements), so
    /// a letter with a combining accent, an emoji or a flag counts as one however many UTF-16 code
    /// units it takes, and a limit means the same for every script.
    /// </summary>
    /// <param name="text">The text to measure.</param>
    /// <returns>How many visible characters the text has.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static int Measure(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text), "There is no text to measure.");
        }

        return IsPlain(text) ? text.Length : new System.Globalization.StringInfo(text).LengthInTextElements;
    }

    /// <summary>Takes the first few visible characters of a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="count">How many visible characters to take.</param>
    /// <returns>The first <paramref name="count"/> visible characters, or the whole text when it is shorter.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Take(string text, int count)
    {
        var length = Measure(text);
        return count >= length ? text : new System.Globalization.StringInfo(text).SubstringByTextElements(0, count);
    }

    /// <summary>Says whether a text has more visible characters than a limit allows, measuring only when the cheap length test cannot settle it.</summary>
    /// <param name="text">The text to judge.</param>
    /// <param name="limit">The most visible characters allowed.</param>
    /// <returns><see langword="true"/> when the text has more than <paramref name="limit"/> visible characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is not positive.</exception>
    public static bool Exceeds(string text, int limit)
    {
        Bounds.Positive(limit, "The limit a text is judged against");
        if (text is null)
        {
            throw Absence.Of<string>(nameof(text), typeof(TextExtent));
        }

        // A text has at most as many visible characters as code units, so a short one is never over.
        return text.Length > limit && Measure(text) > limit;
    }

    /// <summary>Says by how many visible characters a text is over a limit.</summary>
    /// <param name="text">The text to judge.</param>
    /// <param name="limit">The most visible characters allowed.</param>
    /// <returns>How many characters too many the text has, or zero when it fits.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is not positive.</exception>
    public static int Over(string text, int limit) => Exceeds(text, limit) ? Measure(text) - limit : 0;

    /// <summary>
    /// Says whether every character of a text is a letter, digit, symbol or space that stands alone, so the
    /// number of visible characters is simply its length and no text-element scan is needed.
    /// </summary>
    /// <param name="text">The text to look at.</param>
    /// <returns>
    /// <see langword="true"/> when every character is printable ASCII or lies between U+00A0 and U+02FF (before
    /// the combining marks); control characters (a line break joins two code units into one), surrogates and
    /// anything that can combine with its neighbour make it <see langword="false"/>.
    /// </returns>
    private static bool IsPlain(string text)
    {
        foreach (var character in text)
        {
            if (character is not (>= ' ' and <= '~') && character is not (>= '\u00A0' and < '\u0300'))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The longest start of an over-long text a message quotes.</summary>
    private const int Quoted = 24;

    /// <summary>Says how a text overshoots its limit, for the message of a refusal.</summary>
    /// <param name="text">The text that is too long.</param>
    /// <param name="limit">The most characters it may have.</param>
    /// <returns>
    /// "This is 3 too many. It starts "Dear Valued Cus…" and the part over the limit starts "ber One"." and, when some characters are made of several code
    /// units (an accent, an emoji), a note that each visible character is counted once.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is not positive.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> does not exceed <paramref name="limit"/>, so there is nothing to explain.</exception>
    public static string Overflow(string text, int limit)
    {
        var measured = Measure(text);
        Bounds.Positive(limit, "The limit a text overshoots");
        if (measured <= limit)
        {
            throw new ArgumentException($"A text of {measured} visible characters does not overflow a limit of {limit}; there is no overflow to explain.", nameof(text));
        }

        var surplus = measured - limit;
        var start = Excerpt(text);
        return $"This is {surplus} too many. It starts \"{start}\"{PartOver(text, limit, measured)}.{CountingNote(text, measured)}";
    }

    /// <summary>Shortens a text to what a message quotes.</summary>
    /// <param name="text">The text to quote.</param>
    /// <returns>The text with its whitespace squeezed, cut to <see cref="Quoted"/> visible characters with an ellipsis.</returns>
    private static string Excerpt(string text) => LineText.Squeeze(text, Quoted);

    /// <summary>Says where the part over the limit begins, so the reader can see what would be lost.</summary>
    /// <param name="text">The text that is too long.</param>
    /// <param name="limit">The most characters it may have.</param>
    /// <param name="measured">How many visible characters the text has.</param>
    /// <returns>' and the part over the limit starts "ber One"', or nothing when the text is not over the limit.</returns>
    private static string PartOver(string text, int limit, int measured) =>
        measured <= limit
            ? string.Empty
            : $" and the part over the limit starts \"{Excerpt(new System.Globalization.StringInfo(text).SubstringByTextElements(limit))}\"";

    /// <summary>Explains the counting when a text has characters made of several code units.</summary>
    /// <param name="text">The text.</param>
    /// <param name="measured">How many visible characters the text has.</param>
    /// <returns>A sentence saying each visible character counts once, or nothing when every character is one code unit.</returns>
    private static string CountingNote(string text, int measured) =>
        measured == text.Length ? string.Empty : " Each visible character counts once, however many code units it takes.";
}
