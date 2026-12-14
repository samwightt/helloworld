using System.Globalization;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Domain.Analysis;

/// <summary>Counts how often each character, letter, word, line or letter pair occurs in a text.</summary>
internal static class FrequencyCounter
{
    /// <summary>Counts the items of <paramref name="text" />.</summary>
    /// <param name="text">The text to read.</param>
    /// <param name="unit">What to count.</param>
    /// <param name="ignoreCase">Count capitals and lower-case letters as the same item (items are then reported in lower case).</param>
    /// <returns>Each distinct item with its count, most frequent first; ties in ordinal order of the item.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<(string Item, int Count)> Count(string text, FrequencyUnit unit, bool ignoreCase)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Items(text, unit)
            .Select(item => ignoreCase ? item.ToLowerInvariant() : item)
            .GroupBy(item => item, StringComparer.Ordinal)
            .Select(group => (Item: group.Key, Count: group.Count()))
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.Item, StringComparer.Ordinal)
            .ToList();
    }

    private static IEnumerable<string> Items(string text, FrequencyUnit unit) => unit switch
    {
        FrequencyUnit.Words => WordTokenizer.Words(text),
        FrequencyUnit.Lines => LineSplitter.Split(text).Where(line => !string.IsNullOrWhiteSpace(line)),
        FrequencyUnit.Letters => Elements(text).Where(element => char.IsLetter(element, 0)),
        FrequencyUnit.Pairs => WordTokenizer.Words(text).SelectMany(Pairs),
        _ => Elements(text).Where(element => !string.IsNullOrWhiteSpace(element)),
    };

    private static IEnumerable<string> Pairs(string word)
    {
        var letters = Elements(word).Where(element => char.IsLetter(element, 0)).ToList();
        return Enumerable.Range(0, Math.Max(0, letters.Count - 1)).Select(index => letters[index] + letters[index + 1]);
    }

    private static IEnumerable<string> Elements(string text)
    {
        var elements = StringInfo.GetTextElementEnumerator(text);
        while (elements.MoveNext())
        {
            yield return (string)elements.Current;
        }
    }
}
