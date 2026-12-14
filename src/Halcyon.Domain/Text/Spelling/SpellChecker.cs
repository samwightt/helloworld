using System.Text.RegularExpressions;
using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Domain.Text.Spelling;

/// <summary>Finds the words of a text that are missing from a dictionary and suggests close replacements, by edit distance.</summary>
internal sealed partial class SpellChecker
{
    /// <summary>The largest edit distance at which a dictionary word is still suggested.</summary>
    public const int MaximumDistance = 2;

    private readonly HashSet<string> _known;
    private readonly string[] _words;

    /// <summary>Creates a checker.</summary>
    /// <param name="dictionary">The words that count as correctly spelled; case is ignored and blank entries are skipped.</param>
    /// <exception cref="ArgumentNullException"><paramref name="dictionary" /> is <see langword="null" />.</exception>
    public SpellChecker(IEnumerable<string> dictionary)
    {
        ArgumentNullException.ThrowIfNull(dictionary);
        _words = dictionary.Select(word => word.Trim().ToLowerInvariant()).Where(word => word.Length > 0).Distinct().ToArray();
        _known = _words.ToHashSet();
    }

    /// <summary>Gets how many different words the dictionary holds.</summary>
    public int DictionarySize => _words.Length;

    /// <summary>Checks a text.</summary>
    /// <param name="text">The text; a word is a run of letters that may contain inner apostrophes, and single letters are not checked.</param>
    /// <param name="suggestionCount">How many suggestions to give each misspelling, 0 or more.</param>
    /// <returns>Every occurrence of an unknown word, in reading order. Suggestions are the nearest dictionary words within <see cref="MaximumDistance" /> edits, alphabetically among equals, and keep the capitalisation style of the word (Capitalised or UPPER).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="suggestionCount" /> is negative.</exception>
    public IReadOnlyList<Misspelling> Check(string text, int suggestionCount)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfNegative(suggestionCount);
        var cache = new Dictionary<string, IReadOnlyList<string>>();
        var found = new List<Misspelling>();
        var lines = text.Replace("\r\n", "\n").Split('\n');
        for (var index = 0; index < lines.Length; index++)
        {
            foreach (Match match in WordPattern().Matches(lines[index]))
            {
                var word = match.Value.Trim('\'');
                if (word.Length < 2 || _known.Contains(word.ToLowerInvariant()))
                {
                    continue;
                }

                var key = word.ToLowerInvariant();
                if (!cache.TryGetValue(key, out var suggestions))
                {
                    cache[key] = suggestions = suggestionCount == 0
                        ? []
                        : FuzzyMatcher.Rank(_words.Order(StringComparer.Ordinal), key, MaximumDistance, false).Take(suggestionCount).Select(entry => entry.Line).ToArray();
                }

                found.Add(new Misspelling(index + 1, match.Index + 1, word, suggestions.Select(suggestion => MatchCase(word, suggestion)).ToArray()));
            }
        }

        return found;
    }

    private static string MatchCase(string word, string suggestion) =>
        word.All(char.IsUpper) ? suggestion.ToUpperInvariant()
        : char.IsUpper(word[0]) ? char.ToUpperInvariant(suggestion[0]) + suggestion[1..]
        : suggestion;

    [GeneratedRegex(@"\p{L}+(?:'\p{L}+)*'?")]
    private static partial Regex WordPattern();
}
