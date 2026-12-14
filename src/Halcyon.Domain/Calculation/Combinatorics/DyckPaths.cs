using System.Numerics;
using System.Text;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>Dyck words: balanced strings of n pairs of parentheses, counted by the Catalan numbers.</summary>
internal static class DyckPaths
{
    /// <summary>The largest number of pairs.</summary>
    public const int MostPairs = 200;

    /// <summary>Counts the balanced strings of <paramref name="pairs" /> pairs (the Catalan number).</summary>
    /// <param name="pairs">0 to <see cref="MostPairs" />.</param>
    /// <returns>The count.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="pairs" /> is out of range.</exception>
    public static BigInteger Count(int pairs)
    {
        Check(pairs);
        return Completions(pairs * 2, 0, new Dictionary<(int, int), BigInteger>());
    }

    /// <summary>Lists balanced strings in dictionary order, with <c>(</c> before <c>)</c>, lazily.</summary>
    /// <param name="pairs">0 to <see cref="MostPairs" />.</param>
    /// <returns>Each balanced string.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="pairs" /> is out of range.</exception>
    public static IEnumerable<string> List(int pairs)
    {
        Check(pairs);
        return Walk(new StringBuilder(), pairs * 2, 0);
    }

    /// <summary>Finds the balanced string at a position in the dictionary-order list, without listing the ones before it.</summary>
    /// <param name="pairs">0 to <see cref="MostPairs" />.</param>
    /// <param name="index">0 up to one less than <see cref="Count" />.</param>
    /// <returns>The balanced string.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static string At(int pairs, BigInteger index)
    {
        var total = Count(pairs);
        ArgumentOutOfRangeException.ThrowIfNegative(index.Sign);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, total);
        var memo = new Dictionary<(int, int), BigInteger>();
        var word = new StringBuilder();
        int height = 0, left = pairs * 2;
        while (left > 0)
        {
            var opening = height + 1 <= left - 1 ? Completions(left - 1, height + 1, memo) : BigInteger.Zero;
            if (index < opening)
            {
                word.Append('(');
                height++;
            }
            else
            {
                index -= opening;
                word.Append(')');
                height--;
            }

            left--;
        }

        return word.ToString();
    }

    /// <summary>Draws a balanced string as a mountain range of <c>/</c> and <c>\</c>.</summary>
    /// <param name="word">A string of <c>(</c> and <c>)</c> that never dips below zero and ends level.</param>
    /// <returns>The lines of the drawing, highest first.</returns>
    /// <exception cref="ArgumentException">The string is not balanced.</exception>
    public static IReadOnlyList<string> Draw(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        var height = 0;
        var peak = 0;
        var cells = new List<(int Row, char Mark)>();
        foreach (var step in word)
        {
            switch (step)
            {
                case '(':
                    cells.Add((height, '/'));
                    height++;
                    break;
                case ')' when height > 0:
                    height--;
                    cells.Add((height, '\\'));
                    break;
                default:
                    throw new ArgumentException($"'{word}' is not a balanced string of ( and ).", nameof(word));
            }

            peak = Math.Max(peak, height);
        }

        if (height != 0)
        {
            throw new ArgumentException($"'{word}' is not a balanced string of ( and ).", nameof(word));
        }

        return [.. Enumerable.Range(0, peak).Reverse().Select(row => new string([.. cells.Select(cell => cell.Row == row ? cell.Mark : ' ')]).TrimEnd())];
    }

    private static IEnumerable<string> Walk(StringBuilder word, int left, int height)
    {
        if (left == 0)
        {
            yield return word.ToString();
            yield break;
        }

        if (height + 1 <= left - 1)
        {
            word.Append('(');
            foreach (var found in Walk(word, left - 1, height + 1))
            {
                yield return found;
            }

            word.Length--;
        }

        if (height > 0)
        {
            word.Append(')');
            foreach (var found in Walk(word, left - 1, height - 1))
            {
                yield return found;
            }

            word.Length--;
        }
    }

    private static BigInteger Completions(int left, int height, Dictionary<(int, int), BigInteger> memo)
    {
        if (height > left || height < 0 || (left - height) % 2 != 0)
        {
            return BigInteger.Zero;
        }

        if (left == 0)
        {
            return BigInteger.One;
        }

        if (memo.TryGetValue((left, height), out var known))
        {
            return known;
        }

        var ways = Completions(left - 1, height + 1, memo) + Completions(left - 1, height - 1, memo);
        memo[(left, height)] = ways;
        return ways;
    }

    private static void Check(int pairs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pairs);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pairs, MostPairs);
    }
}
