using System.Numerics;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>The coin-change problem: the fewest coins that make an amount, the greedy answer for comparison, and the number of distinct ways to pay.</summary>
internal static class CoinChange
{
    /// <summary>The largest amount solved; the tables stay small and instant.</summary>
    public const int MostAmount = 1_000_000;

    /// <summary>The most coin values accepted.</summary>
    public const int MostDenominations = 20;

    /// <summary>Checks a set of coin values and puts them in descending order.</summary>
    /// <param name="denominations">Positive whole values; duplicates are merged.</param>
    /// <returns>The distinct values, largest first.</returns>
    /// <exception cref="ArgumentException">There are none, too many, or one is not positive.</exception>
    public static IReadOnlyList<int> Normalise(IEnumerable<int> denominations)
    {
        ArgumentNullException.ThrowIfNull(denominations);
        var values = denominations.Distinct().OrderDescending().ToList();
        if (values.Count == 0 || values.Count > MostDenominations || values[^1] < 1)
        {
            throw new ArgumentException($"Give 1 to {MostDenominations} positive coin values.", nameof(denominations));
        }

        return values;
    }

    /// <summary>Finds the fewest coins that sum to an amount, by dynamic programming.</summary>
    /// <param name="amount">0 to <see cref="MostAmount" />.</param>
    /// <param name="denominations">The coin values.</param>
    /// <returns>The coins, largest first, or <see langword="null" /> when the amount cannot be made.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount" /> is out of range.</exception>
    public static IReadOnlyList<int>? Fewest(int amount, IReadOnlyList<int> denominations)
    {
        Check(amount);
        var best = new int[amount + 1];
        var last = new int[amount + 1];
        for (var total = 1; total <= amount; total++)
        {
            best[total] = int.MaxValue;
            foreach (var coin in denominations.Where(coin => coin <= total && best[total - coin] != int.MaxValue))
            {
                if (best[total - coin] + 1 < best[total])
                {
                    best[total] = best[total - coin] + 1;
                    last[total] = coin;
                }
            }
        }

        if (best[amount] == int.MaxValue)
        {
            return null;
        }

        var coins = new List<int>();
        for (var left = amount; left > 0; left -= last[left])
        {
            coins.Add(last[left]);
        }

        return [.. coins.OrderDescending()];
    }

    /// <summary>Pays an amount by always taking the largest coin that fits.</summary>
    /// <param name="amount">0 to <see cref="MostAmount" />.</param>
    /// <param name="denominations">The coin values, largest first (as <see cref="Normalise" /> returns them).</param>
    /// <returns>The coins taken, or <see langword="null" /> when the greedy method gets stuck with something left over.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount" /> is out of range.</exception>
    public static IReadOnlyList<int>? Greedy(int amount, IReadOnlyList<int> denominations)
    {
        Check(amount);
        var coins = new List<int>();
        var left = amount;
        foreach (var coin in denominations)
        {
            for (; left >= coin; left -= coin)
            {
                coins.Add(coin);
            }
        }

        return left == 0 ? coins : null;
    }

    /// <summary>Counts the distinct combinations of coins that sum to an amount (order does not matter).</summary>
    /// <param name="amount">0 to <see cref="MostAmount" />.</param>
    /// <param name="denominations">The coin values.</param>
    /// <returns>The number of ways; 1 for an amount of zero.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount" /> is out of range.</exception>
    public static BigInteger Ways(int amount, IReadOnlyList<int> denominations)
    {
        Check(amount);
        var ways = new BigInteger[amount + 1];
        ways[0] = BigInteger.One;
        foreach (var coin in denominations)
        {
            for (var total = coin; total <= amount; total++)
            {
                ways[total] += ways[total - coin];
            }
        }

        return ways[amount];
    }

    private static void Check(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(amount, MostAmount);
    }
}
