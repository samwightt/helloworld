using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Domain.Text.Poetry;

/// <summary>Composes haiku (lines of 5, 7 and 5 syllables) from the words of a text, choosing words at random so that each line scans exactly.</summary>
internal static class HaikuMaker
{
    private static readonly int[] Pattern = [5, 7, 5];

    /// <summary>Makes haiku.</summary>
    /// <param name="text">The text whose words are the vocabulary; only words made of letters (and inner apostrophes or hyphens) are used.</param>
    /// <param name="count">How many haiku to make; at least 1.</param>
    /// <param name="random">The source of chance; a seeded generator makes the poems repeatable.</param>
    /// <returns>Each haiku as its three lines, in lower case.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is less than 1.</exception>
    /// <exception cref="InvalidOperationException">The vocabulary cannot make a line of 5 or 7 syllables (for example, only a few long words).</exception>
    public static IReadOnlyList<IReadOnlyList<string>> Make(string text, int count, Random random)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        var vocabulary = WordTokenizer.Words(text)
            .Select(word => word.ToLowerInvariant())
            .Where(word => word.All(character => char.IsLetter(character) || character is '\'' or '’' or '-'))
            .Distinct(StringComparer.Ordinal)
            .Select(word => (Word: word, Syllables: SyllableCounter.Count(word)))
            .ToList();
        var reachable = Reachable(vocabulary.Select(entry => entry.Syllables), Pattern.Max());
        if (Pattern.Any(length => !reachable[length]))
        {
            throw new InvalidOperationException("The text does not have words that fit lines of 5 and 7 syllables; give it more (and shorter) words.");
        }

        return Enumerable.Range(0, count)
            .Select(_ => (IReadOnlyList<string>)Pattern.Select(length => Line(vocabulary, reachable, length, random)).ToList())
            .ToList();
    }

    private static bool[] Reachable(IEnumerable<int> syllables, int most)
    {
        var sizes = syllables.Distinct().ToList();
        var reachable = new bool[most + 1];
        reachable[0] = true;
        for (var total = 1; total <= most; total++)
        {
            reachable[total] = sizes.Any(size => size <= total && reachable[total - size]);
        }

        return reachable;
    }

    private static string Line(List<(string Word, int Syllables)> vocabulary, bool[] reachable, int length, Random random)
    {
        var words = new List<string>();
        var remaining = length;
        while (remaining > 0)
        {
            var options = vocabulary.Where(entry => entry.Syllables <= remaining && reachable[remaining - entry.Syllables]).ToList();
            var chosen = options[random.Next(options.Count)];
            words.Add(chosen.Word);
            remaining -= chosen.Syllables;
        }

        return string.Join(' ', words);
    }
}
