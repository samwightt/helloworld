using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Domain.Text.Anagrams;

/// <summary>
/// Finds anagrams among the words of a text, which doubles as the dictionary, so a word list, a book or a sentence all work.
/// Words are compared by their letters alone, ignoring case, accents' base letters as written, digits, apostrophes and hyphens.
/// </summary>
internal static class AnagramFinder
{
    /// <summary>Groups the words that are anagrams of each other.</summary>
    /// <param name="text">The text whose words are examined.</param>
    /// <param name="minLength">Ignore words with fewer letters than this; at least 1.</param>
    /// <returns>Each group of two or more different words (lower case, alphabetical), the biggest groups first, then in alphabetical order of their first word.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minLength" /> is less than 1.</exception>
    public static IReadOnlyList<IReadOnlyList<string>> Groups(string text, int minLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(minLength, 1);
        return Candidates(text, minLength)
            .GroupBy(word => Key(word), StringComparer.Ordinal)
            .Select(group => (IReadOnlyList<string>)group.Order(StringComparer.Ordinal).ToList())
            .Where(group => group.Count > 1)
            .OrderByDescending(group => group.Count)
            .ThenBy(group => group[0], StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>Finds the words that can be made from some letters.</summary>
    /// <param name="text">The text whose words are examined.</param>
    /// <param name="letters">The letters on offer; anything that is not a letter is ignored.</param>
    /// <param name="partial"><see langword="false" /> to want words that use every letter exactly once (true anagrams); <see langword="true" /> to accept words that use only some of them.</param>
    /// <param name="minLength">Ignore words with fewer letters than this; at least 1.</param>
    /// <returns>The different words (lower case) that fit, longest first and then alphabetical; a word equal to the letters themselves is included.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minLength" /> is less than 1.</exception>
    public static IReadOnlyList<string> Matching(string text, string letters, bool partial, int minLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(letters);
        ArgumentOutOfRangeException.ThrowIfLessThan(minLength, 1);
        var target = Key(letters);
        var available = Counts(target);
        return Candidates(text, minLength)
            .Where(word => partial ? Fits(Counts(Key(word)), available) : Key(word) == target)
            .OrderByDescending(word => Key(word).Length)
            .ThenBy(word => word, StringComparer.Ordinal)
            .ToList();
    }

    private static IEnumerable<string> Candidates(string text, int minLength) =>
        WordTokenizer.Words(text)
            .Select(word => word.ToLowerInvariant())
            .Where(word => Key(word).Length >= minLength)
            .Distinct(StringComparer.Ordinal);

    private static string Key(string word) => new(word.ToLowerInvariant().Where(char.IsLetter).Order().ToArray());

    private static Dictionary<char, int> Counts(string key) => key.GroupBy(letter => letter).ToDictionary(group => group.Key, group => group.Count());

    private static bool Fits(Dictionary<char, int> word, Dictionary<char, int> available) =>
        word.All(pair => available.TryGetValue(pair.Key, out var have) && have >= pair.Value);
}
