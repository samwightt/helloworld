using System.Text.RegularExpressions;
using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Domain.Text.Digesting;

/// <summary>Summarises a text by keeping its most representative sentences (a frequency-based extractive summary).</summary>
internal static partial class TextDigester
{
    private static readonly HashSet<string> FillerWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "the", "and", "or", "but", "of", "to", "in", "on", "at", "by", "for", "with", "is", "are", "was", "were", "be",
        "it", "its", "as", "that", "this", "these", "those", "from", "has", "have", "had", "not", "so", "if", "then", "than",
    };

    /// <summary>Splits <paramref name="text" /> into sentences.</summary>
    /// <param name="text">The text to split.</param>
    /// <returns>The sentences in order, each trimmed and with its closing punctuation; blank sentences are dropped.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<string> Sentences(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return SentenceBreak().Split(text).Select(sentence => Whitespace().Replace(sentence, " ").Trim()).Where(sentence => sentence.Length > 0).ToArray();
    }

    /// <summary>Picks the sentences that best represent the text.</summary>
    /// <param name="text">The text to summarise.</param>
    /// <param name="count">How many sentences to keep, at least 1.</param>
    /// <returns>
    /// Up to <paramref name="count" /> sentences in their original order. A sentence scores the average frequency, across the whole text,
    /// of its meaningful words (filler such as "the" is ignored), so sentences built from the text's recurring themes win; ties go to the earlier sentence.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is less than 1.</exception>
    public static IReadOnlyList<string> Digest(string text, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        var sentences = Sentences(text);
        var frequencies = Meaningful(text).GroupBy(word => word, StringComparer.OrdinalIgnoreCase).ToDictionary(group => group.Key, group => group.Count(), StringComparer.OrdinalIgnoreCase);
        return sentences
            .Select((sentence, index) => (sentence, index, score: Score(sentence, frequencies)))
            .OrderByDescending(entry => entry.score)
            .ThenBy(entry => entry.index)
            .Take(count)
            .OrderBy(entry => entry.index)
            .Select(entry => entry.sentence)
            .ToArray();
    }

    private static double Score(string sentence, Dictionary<string, int> frequencies)
    {
        var words = Meaningful(sentence).ToArray();
        return words.Length == 0 ? 0 : words.Average(word => frequencies[word]);
    }

    private static IEnumerable<string> Meaningful(string text) => WordTokenizer.Words(text).Where(word => !FillerWords.Contains(word));

    [GeneratedRegex(@"(?<=[.!?]['""”’)]?)\s+")]
    private static partial Regex SentenceBreak();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
