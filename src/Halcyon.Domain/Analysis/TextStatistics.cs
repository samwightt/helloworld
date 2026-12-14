using System.Text.RegularExpressions;

namespace Halcyon.Domain.Analysis;

/// <summary>Counts and measures a piece of text: its size, how many words and sentences it has, which words it uses most and how long it takes to read.</summary>
internal sealed partial class TextStatistics
{
    /// <summary>Words a person reads per minute, used for <see cref="ReadingMinutes"/>.</summary>
    public const int WordsPerMinute = 200;

    private readonly string[] _words;
    private readonly Dictionary<string, int> _frequencies;

    private TextStatistics(string text)
    {
        Characters = text.Length;
        Lines = text.Length == 0 ? 0 : text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n').Length;
        _words = WordPattern().Matches(text).Select(match => match.Value).ToArray();
        _frequencies = _words.GroupBy(word => word.ToLowerInvariant(), StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        Sentences = SentenceEnd().Matches(text).Count + (text.TrimEnd().Length > 0 && !EndsSentence(text) ? 1 : 0);
    }

    /// <summary>The number of characters, line breaks included.</summary>
    public int Characters { get; }

    /// <summary>The number of lines (a final line break does not start another).</summary>
    public int Lines { get; }

    /// <summary>The number of sentences: runs ending in <c>.</c>, <c>!</c> or <c>?</c>, plus a last one without such a mark.</summary>
    public int Sentences { get; }

    /// <summary>The number of words: runs of letters, digits and inner apostrophes or hyphens.</summary>
    public int Words => _words.Length;

    /// <summary>The number of different words, ignoring case.</summary>
    public int UniqueWords => _frequencies.Count;

    /// <summary>The mean length of a word in characters, or 0 when there are none.</summary>
    public double AverageWordLength => _words.Length == 0 ? 0 : _words.Average(word => word.Length);

    /// <summary>The longest word (the first when several tie), or an empty string when there are none.</summary>
    public string LongestWord => _words.Length == 0 ? "" : _words.MaxBy(word => word.Length)!;

    /// <summary>The time to read the text at <see cref="WordsPerMinute"/>, in minutes.</summary>
    public double ReadingMinutes => (double)_words.Length / WordsPerMinute;

    /// <summary>Reads a text.</summary>
    /// <param name="text">The text to measure.</param>
    /// <returns>Its statistics.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static TextStatistics Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new TextStatistics(text);
    }

    /// <summary>The most used words.</summary>
    /// <param name="count">How many to give, 0 or more.</param>
    /// <param name="minLength">Ignore words shorter than this, 1 or more.</param>
    /// <returns>Up to <paramref name="count"/> words in lower case with their counts, most used first; ties in alphabetical order.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative or <paramref name="minLength"/> is less than 1.</exception>
    public IReadOnlyList<(string Word, int Count)> TopWords(int count, int minLength = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfLessThan(minLength, 1);
        return _frequencies
            .Where(pair => pair.Key.Length >= minLength)
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Take(count)
            .Select(pair => (pair.Key, pair.Value))
            .ToArray();
    }

    private static bool EndsSentence(string text)
    {
        var trimmed = text.TrimEnd();
        return trimmed.EndsWith('.') || trimmed.EndsWith('!') || trimmed.EndsWith('?');
    }

    [GeneratedRegex(@"[\p{L}\p{N}]+(?:['’-][\p{L}\p{N}]+)*")]
    private static partial Regex WordPattern();

    [GeneratedRegex(@"[.!?]+(?=\s|$)")]
    private static partial Regex SentenceEnd();
}
