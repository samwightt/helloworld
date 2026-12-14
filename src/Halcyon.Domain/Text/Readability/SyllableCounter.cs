namespace Halcyon.Domain.Text.Readability;

/// <summary>Estimates how many syllables an English word has, by counting groups of vowels and discounting a silent final e.</summary>
internal static class SyllableCounter
{
    private const string Vowels = "aeiouy";

    /// <summary>Counts the syllables in a word.</summary>
    /// <param name="word">The word; letters other than a to z (apostrophes, hyphens, accents) are ignored.</param>
    /// <returns>At least 1 for any word with letters, 0 for a word with none.</returns>
    public static int Count(string word)
    {
        var letters = new string(word.ToLowerInvariant().Where(letter => letter is >= 'a' and <= 'z').ToArray());
        if (letters.Length == 0)
        {
            return 0;
        }

        var groups = 0;
        for (var index = 0; index < letters.Length; index++)
        {
            if (Vowels.Contains(letters[index]) && (index == 0 || !Vowels.Contains(letters[index - 1])))
            {
                groups++;
            }
        }

        if (SilentFinalE(letters))
        {
            groups--;
        }

        return Math.Max(1, groups);
    }

    private static bool SilentFinalE(string letters)
    {
        var endsLikeTable = letters.EndsWith("le", StringComparison.Ordinal) && letters.Length > 2 && !Vowels.Contains(letters[^3]);
        return letters.Length > 2 && letters[^1] == 'e' && !Vowels.Contains(letters[^2]) && !endsLikeTable;
    }
}
