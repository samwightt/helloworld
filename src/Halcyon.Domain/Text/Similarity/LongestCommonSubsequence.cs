using System.Text;

namespace Halcyon.Domain.Text.Similarity;

/// <summary>
/// The longest common subsequence of two texts: the longest run of characters that appear in both in the same order, though not necessarily side by side.
/// </summary>
/// <param name="Text">The subsequence, in the first text's spelling.</param>
/// <param name="FirstIndexes">Where each of its characters sits in the first text.</param>
/// <param name="SecondIndexes">Where each of its characters sits in the second text.</param>
internal sealed record LongestCommonSubsequence(string Text, IReadOnlyList<int> FirstIndexes, IReadOnlyList<int> SecondIndexes)
{
    /// <summary>The longest text accepted, so the table stays at a few million cells.</summary>
    public const int MostLength = 2000;

    /// <summary>Finds a longest common subsequence by dynamic programming; ties are broken towards earlier characters of the first text.</summary>
    /// <param name="first">The first text.</param>
    /// <param name="second">The second text.</param>
    /// <param name="ignoreCase">Whether letters match regardless of case.</param>
    /// <returns>The subsequence and where it sits in each text.</returns>
    /// <exception cref="ArgumentException">A text is longer than <see cref="MostLength" />.</exception>
    public static LongestCommonSubsequence Find(string first, string second, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (first.Length > MostLength || second.Length > MostLength)
        {
            throw new ArgumentException($"Each text may be at most {MostLength} characters.");
        }

        bool Same(int a, int b) => ignoreCase ? char.ToUpperInvariant(first[a]) == char.ToUpperInvariant(second[b]) : first[a] == second[b];
        var length = new int[first.Length + 1, second.Length + 1];
        for (var a = first.Length - 1; a >= 0; a--)
        {
            for (var b = second.Length - 1; b >= 0; b--)
            {
                length[a, b] = Same(a, b) ? length[a + 1, b + 1] + 1 : Math.Max(length[a + 1, b], length[a, b + 1]);
            }
        }

        var text = new StringBuilder();
        List<int> firstIndexes = [], secondIndexes = [];
        for (int a = 0, b = 0; a < first.Length && b < second.Length;)
        {
            if (Same(a, b))
            {
                text.Append(first[a]);
                firstIndexes.Add(a++);
                secondIndexes.Add(b++);
            }
            else if (length[a + 1, b] >= length[a, b + 1])
            {
                a++;
            }
            else
            {
                b++;
            }
        }

        return new LongestCommonSubsequence(text.ToString(), firstIndexes, secondIndexes);
    }
}
