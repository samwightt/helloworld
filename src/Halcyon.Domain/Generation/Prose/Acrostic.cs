namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// Writes an acrostic: one line of generated text for each letter of a word, each line beginning with that letter, so the first
/// letters read down spell the word.
/// </summary>
internal static class Acrostic
{
    /// <summary>The most letters an acrostic may spell.</summary>
    public const int MostLetters = 60;

    /// <summary>The most words one line may have.</summary>
    public const int MostWordsPerLine = 40;

    /// <summary>
    /// Writes the lines.
    /// </summary>
    /// <param name="word">What to spell; only letters count, other characters (spaces, punctuation, digits) are skipped.</param>
    /// <param name="chain">Where the lines' words come from.</param>
    /// <param name="wordsPerLine">How many words each line has, from 1 to <see cref="MostWordsPerLine" />.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>One line per letter, each starting with that letter.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="wordsPerLine" /> is out of range.</exception>
    /// <exception cref="ArgumentException">The word has no letters, too many, or the sample has no word starting with one of them.</exception>
    public static IReadOnlyList<string> Write(string word, MarkovChain chain, int wordsPerLine, Random random)
    {
        ArgumentNullException.ThrowIfNull(word);
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(wordsPerLine, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(wordsPerLine, MostWordsPerLine);
        var letters = word.Where(char.IsLetter).ToList();
        if (letters.Count == 0 || letters.Count > MostLetters)
        {
            throw new ArgumentException($"Give between 1 and {MostLetters} letters to spell.", nameof(word));
        }

        return letters.Select(letter => chain.GenerateStartingWith(letter, wordsPerLine, random)).ToList();
    }
}
