using System.Numerics;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>Stirling numbers of both kinds and Bell numbers, computed exactly with Pascal-style recurrences.</summary>
internal static class StirlingNumbers
{
    /// <summary>The largest row that can be computed.</summary>
    public const int MostRow = 200;

    /// <summary>Gets row <paramref name="n" /> of the Stirling numbers of the second kind: the ways to split n items into k non-empty groups, for k = 0 to n.</summary>
    /// <param name="n">0 to <see cref="MostRow" />.</param>
    /// <returns>S(n, 0) … S(n, n).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n" /> is out of range.</exception>
    public static IReadOnlyList<BigInteger> SecondKind(int n) => Row(n, (_, k) => k);

    /// <summary>Gets row <paramref name="n" /> of the unsigned Stirling numbers of the first kind: the permutations of n items with k cycles, for k = 0 to n.</summary>
    /// <param name="n">0 to <see cref="MostRow" />.</param>
    /// <returns>c(n, 0) … c(n, n).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n" /> is out of range.</exception>
    public static IReadOnlyList<BigInteger> FirstKind(int n) => Row(n, (previous, _) => previous);

    /// <summary>Gets the Bell number: the ways to partition a set of n items into any number of groups.</summary>
    /// <param name="n">0 to <see cref="MostRow" />.</param>
    /// <returns>The Bell number.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n" /> is out of range.</exception>
    public static BigInteger Bell(int n) => SecondKind(n).Aggregate(BigInteger.Zero, (total, value) => total + value);

    /// <summary>Builds a triangle row by row with <c>T(m, k) = weight(m − 1, k) · T(m − 1, k) + T(m − 1, k − 1)</c>.</summary>
    private static BigInteger[] Row(int n, Func<int, int, int> weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(n, MostRow);
        BigInteger[] row = [1];
        for (var m = 1; m <= n; m++)
        {
            var next = new BigInteger[m + 1];
            for (var k = 0; k <= m; k++)
            {
                var above = k < m ? weight(m - 1, k) * row[k] : BigInteger.Zero;
                next[k] = above + (k > 0 ? row[k - 1] : BigInteger.Zero);
            }

            row = next;
        }

        return row;
    }
}
