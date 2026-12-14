namespace Halcyon.Domain.Text;

/// <summary>
/// The one definition of what counts as a vowel (a, e, i, o or u, in either case). Name orders, banner
/// placeholders and the choice of "a" or "an" all ask the same question, so they ask it here rather than each
/// keeping its own copy of the letters.
/// </summary>
internal static class Vowels
{
    /// <summary>Says whether a character is a vowel.</summary>
    /// <param name="letter">The character.</param>
    /// <returns><see langword="true"/> for a, e, i, o and u in either case; accented letters are not counted.</returns>
    public static bool Is(char letter) => "aeiouAEIOU".Contains(letter);

    /// <summary>Counts the vowels in some text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>How many of its characters are vowels.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static int Count(string text) => Argument.NotNull(text, typeof(Vowels)).Count(Is);

    /// <summary>Counts the letters in some text that are not vowels.</summary>
    /// <param name="text">The text.</param>
    /// <returns>How many of its characters are letters other than a, e, i, o and u; digits, spaces and punctuation are not counted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static int CountConsonants(string text) => Argument.NotNull(text, typeof(Vowels)).Count(letter => char.IsLetter(letter) && !Is(letter));
}
