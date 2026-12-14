using System.Numerics;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>Counts and lists the ways of writing a whole number as a sum of positive whole numbers, ignoring order.</summary>
internal static class IntegerPartitions
{
    /// <summary>The largest number that may be partitioned.</summary>
    public const int Most = 1000;

    /// <summary>Counts the partitions of a number.</summary>
    /// <param name="n">0 to <see cref="Most" />.</param>
    /// <param name="largestPart">No part may exceed this; at least 1.</param>
    /// <param name="distinct">Whether every part must differ.</param>
    /// <returns>The exact count (<c>p(100)</c> is 190569292).</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static BigInteger Count(int n, int largestPart, bool distinct)
    {
        Check(n, largestPart);
        var ways = new BigInteger[n + 1];
        ways[0] = 1;
        for (var part = 1; part <= Math.Min(largestPart, n); part++)
        {
            if (distinct)
            {
                for (var total = n; total >= part; total--)
                {
                    ways[total] += ways[total - part];
                }
            }
            else
            {
                for (var total = part; total <= n; total++)
                {
                    ways[total] += ways[total - part];
                }
            }
        }

        return ways[n];
    }

    /// <summary>Lists partitions lazily, largest first parts first (5 gives 5, 4+1, 3+2, 3+1+1, …).</summary>
    /// <param name="n">0 to <see cref="Most" />.</param>
    /// <param name="largestPart">No part may exceed this; at least 1.</param>
    /// <param name="distinct">Whether every part must differ.</param>
    /// <returns>Each partition as its parts in decreasing order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static IEnumerable<IReadOnlyList<int>> List(int n, int largestPart, bool distinct)
    {
        Check(n, largestPart);
        return Walk(n, Math.Min(largestPart, n), distinct, []);
    }

    private static void Check(int n, int largestPart)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(n, Most);
        ArgumentOutOfRangeException.ThrowIfLessThan(largestPart, 1);
    }

    private static IEnumerable<IReadOnlyList<int>> Walk(int remaining, int largest, bool distinct, List<int> prefix)
    {
        if (remaining == 0)
        {
            yield return [.. prefix];
            yield break;
        }

        for (var part = Math.Min(largest, remaining); part >= 1; part--)
        {
            prefix.Add(part);
            foreach (var partition in Walk(remaining - part, distinct ? part - 1 : part, distinct, prefix))
            {
                yield return partition;
            }

            prefix.RemoveAt(prefix.Count - 1);
        }
    }
}
