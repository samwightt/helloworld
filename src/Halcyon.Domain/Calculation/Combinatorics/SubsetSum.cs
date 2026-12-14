using System.Numerics;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>The subset-sum problem over positive whole numbers: how many selections add up to a target, and which ones.</summary>
internal static class SubsetSum
{
    /// <summary>The largest target accepted; the counting table stays small.</summary>
    public const int MostTarget = 1_000_000;

    /// <summary>The most numbers accepted.</summary>
    public const int MostNumbers = 60;

    /// <summary>Counts the selections of numbers (by position, so equal numbers at different positions count separately) that sum to the target.</summary>
    /// <param name="numbers">Positive whole numbers.</param>
    /// <param name="target">1 to <see cref="MostTarget" />.</param>
    /// <returns>The number of selections; selections are non-empty because the target is positive.</returns>
    /// <exception cref="ArgumentException">There are too many numbers or one is not positive.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The target is out of range.</exception>
    public static BigInteger Count(IReadOnlyList<int> numbers, int target)
    {
        Check(numbers, target);
        var ways = new BigInteger[target + 1];
        ways[0] = BigInteger.One;
        foreach (var number in numbers.Where(number => number <= target))
        {
            for (var sum = target; sum >= number; sum--)
            {
                ways[sum] += ways[sum - number];
            }
        }

        return ways[target];
    }

    /// <summary>Lists the selections that sum to the target, in order of which positions they use, lazily.</summary>
    /// <param name="numbers">Positive whole numbers.</param>
    /// <param name="target">1 to <see cref="MostTarget" />.</param>
    /// <returns>Each selection, its numbers in input order.</returns>
    /// <exception cref="ArgumentException">There are too many numbers or one is not positive.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The target is out of range.</exception>
    public static IEnumerable<IReadOnlyList<int>> Find(IReadOnlyList<int> numbers, int target)
    {
        Check(numbers, target);
        var remaining = new long[numbers.Count + 1];
        for (var index = numbers.Count - 1; index >= 0; index--)
        {
            remaining[index] = remaining[index + 1] + numbers[index];
        }

        return Search(numbers, remaining, 0, target, []);
    }

    private static void Check(IReadOnlyList<int> numbers, int target)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        ArgumentOutOfRangeException.ThrowIfLessThan(target, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(target, MostTarget);
        if (numbers.Count > MostNumbers || numbers.Any(number => number < 1))
        {
            throw new ArgumentException($"Give at most {MostNumbers} positive whole numbers.", nameof(numbers));
        }
    }

    private static IEnumerable<IReadOnlyList<int>> Search(IReadOnlyList<int> numbers, long[] remaining, int index, int left, List<int> chosen)
    {
        if (left == 0)
        {
            yield return [.. chosen];
            yield break;
        }

        if (index == numbers.Count || remaining[index] < left)
        {
            yield break;
        }

        if (numbers[index] <= left)
        {
            chosen.Add(numbers[index]);
            foreach (var found in Search(numbers, remaining, index + 1, left - numbers[index], chosen))
            {
                yield return found;
            }

            chosen.RemoveAt(chosen.Count - 1);
        }

        foreach (var found in Search(numbers, remaining, index + 1, left, chosen))
        {
            yield return found;
        }
    }
}
