using System.Text.RegularExpressions;

namespace Halcyon.Domain.Text.Similarity;

/// <summary>How alike two texts are, by several measures.</summary>
/// <param name="EditSimilarity">1 minus the edit distance over the longer length, from 0 to 1; <see langword="null" /> when a text is too long to compare character by character.</param>
/// <param name="WordOverlap">The Jaccard index of the two sets of words: shared words over all distinct words, from 0 to 1.</param>
/// <param name="Cosine">The cosine similarity of the two word-count vectors, from 0 to 1.</param>
/// <param name="CommonRun">The longest stretch of text found in both.</param>
/// <param name="SharedWords">How many distinct words both texts use.</param>
internal sealed record TextComparison(double? EditSimilarity, double WordOverlap, double Cosine, string CommonRun, int SharedWords)
{
    /// <summary>The longest text compared character by character.</summary>
    public const int MostCharacters = 5000;

    /// <summary>Compares two texts; case is ignored for the word measures.</summary>
    /// <param name="first">The first text.</param>
    /// <param name="second">The second text.</param>
    /// <returns>The comparison.</returns>
    public static TextComparison Compare(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var (left, right) = (Counts(first), Counts(second));
        var shared = left.Keys.Intersect(right.Keys).Count();
        var union = left.Keys.Union(right.Keys).Count();
        var dot = left.Sum(pair => (double)pair.Value * right.GetValueOrDefault(pair.Key));
        var norm = Math.Sqrt(left.Values.Sum(v => (double)v * v)) * Math.Sqrt(right.Values.Sum(v => (double)v * v));
        var longest = Math.Max(first.Length, second.Length);
        double? edit = first.Length > MostCharacters || second.Length > MostCharacters ? null : longest == 0 ? 1 : 1 - ((double)EditDistance.Between(first, second) / longest);
        return new TextComparison(edit, union == 0 ? 1 : (double)shared / union, norm == 0 ? (left.Count == 0 && right.Count == 0 ? 1 : 0) : dot / norm, LongestCommonRun(first, second), shared);
    }

    private static Dictionary<string, int> Counts(string text) =>
        Regex.Matches(text.ToLowerInvariant(), @"\p{L}+(?:['’-]\p{L}+)*").GroupBy(match => match.Value).ToDictionary(group => group.Key, group => group.Count());

    private static string LongestCommonRun(string first, string second)
    {
        if (first.Length > MostCharacters || second.Length > MostCharacters)
        {
            return string.Empty;
        }

        var (best, end) = (0, 0);
        var previous = new int[second.Length + 1];
        for (var i = 1; i <= first.Length; i++)
        {
            var current = new int[second.Length + 1];
            for (var j = 1; j <= second.Length; j++)
            {
                if (first[i - 1] == second[j - 1])
                {
                    current[j] = previous[j - 1] + 1;
                    if (current[j] > best)
                    {
                        (best, end) = (current[j], i);
                    }
                }
            }

            previous = current;
        }

        return first[(end - best)..end];
    }
}
