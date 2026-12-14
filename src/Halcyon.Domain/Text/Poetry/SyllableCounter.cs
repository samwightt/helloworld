namespace Halcyon.Domain.Text.Poetry;

/// <summary>
/// Estimates how many syllables an English word has by counting groups of vowels and discounting the common silent endings.
/// It is a heuristic (English spelling is irregular), good enough to build poems that scan most of the time.
/// </summary>
internal static class SyllableCounter
{
    /// <summary>Estimates the syllables of <paramref name="word" />.</summary>
    /// <param name="word">A word; case and any non-letters are ignored.</param>
    /// <returns>The estimate, at least 1 for a word with a letter, and 0 for a word with no letters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="word" /> is <see langword="null" />.</exception>
    public static int Count(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        var letters = new string(word.ToLowerInvariant().Where(char.IsLetter).ToArray());
        if (letters.Length == 0)
        {
            return 0;
        }

        var groups = 0;
        var inVowels = false;
        foreach (var letter in letters)
        {
            var isVowel = "aeiouy".Contains(letter);
            if (isVowel && !inVowels)
            {
                groups++;
            }

            inVowels = isVowel;
        }

        if (EndsInSilentE(letters) || EndsInSilentEd(letters))
        {
            groups--;
        }

        return Math.Max(1, groups);
    }

    private static bool EndsInSilentE(string letters) =>
        letters.Length > 2
        && letters[^1] == 'e'
        && !"aeiouy".Contains(letters[^2])
        && !(letters[^2] == 'l' && letters.Length > 2 && !"aeiouy".Contains(letters[^3]));

    private static bool EndsInSilentEd(string letters) =>
        letters.Length > 3
        && letters.EndsWith("ed", StringComparison.Ordinal)
        && !"aeiouydt".Contains(letters[^3]);
}
