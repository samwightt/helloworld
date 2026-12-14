using System.Numerics;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>Lists permutations and combinations of items in a fixed, predictable order, lazily so that huge counts cost nothing until read.</summary>
internal static class Arrangements
{
    /// <summary>Counts the ordered arrangements of <paramref name="size" /> items chosen from <paramref name="items" /> (n! / (n-k)!).</summary>
    /// <param name="items">How many items there are.</param>
    /// <param name="size">How many are chosen, 0 to <paramref name="items" />.</param>
    /// <returns>The number of permutations.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is outside 0 to the number of items.</exception>
    public static BigInteger CountPermutations(int items, int size)
    {
        CheckSize(items, size);
        var count = BigInteger.One;
        for (var factor = items; factor > items - size; factor--)
        {
            count *= factor;
        }

        return count;
    }

    /// <summary>Counts the unordered selections of <paramref name="size" /> items from <paramref name="items" /> (n choose k).</summary>
    /// <param name="items">How many items there are.</param>
    /// <param name="size">How many are chosen, 0 to <paramref name="items" />.</param>
    /// <returns>The number of combinations.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is outside 0 to the number of items.</exception>
    public static BigInteger CountCombinations(int items, int size)
    {
        CheckSize(items, size);
        var count = BigInteger.One;
        for (var step = 1; step <= Math.Min(size, items - size); step++)
        {
            count = count * (items - step + 1) / step;
        }

        return count;
    }

    /// <summary>Lists the ordered arrangements of <paramref name="size" /> items, in lexicographic order of their positions.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items; equal items at different positions count as different.</param>
    /// <param name="size">How many to choose, 0 to the number of items.</param>
    /// <returns>Each arrangement as a list.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is outside 0 to the number of items.</exception>
    public static IEnumerable<IReadOnlyList<T>> Permutations<T>(IReadOnlyList<T> items, int size)
    {
        CheckSize(items.Count, size);
        return PermutationsFrom(items, size, [], new bool[items.Count]);
    }

    /// <summary>Lists the unordered selections of <paramref name="size" /> items, each in input order, in lexicographic order of their positions.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <param name="size">How many to choose, 0 to the number of items.</param>
    /// <returns>Each selection as a list.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is outside 0 to the number of items.</exception>
    public static IEnumerable<IReadOnlyList<T>> Combinations<T>(IReadOnlyList<T> items, int size)
    {
        CheckSize(items.Count, size);
        return CombinationsFrom(items, size, 0, []);
    }

    private static void CheckSize(int items, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, items);
    }

    private static IEnumerable<IReadOnlyList<T>> PermutationsFrom<T>(IReadOnlyList<T> items, int size, List<T> chosen, bool[] used)
    {
        if (chosen.Count == size)
        {
            yield return [.. chosen];
            yield break;
        }

        for (var index = 0; index < items.Count; index++)
        {
            if (used[index])
            {
                continue;
            }

            used[index] = true;
            chosen.Add(items[index]);
            foreach (var arrangement in PermutationsFrom(items, size, chosen, used))
            {
                yield return arrangement;
            }

            chosen.RemoveAt(chosen.Count - 1);
            used[index] = false;
        }
    }

    private static IEnumerable<IReadOnlyList<T>> CombinationsFrom<T>(IReadOnlyList<T> items, int size, int start, List<T> chosen)
    {
        if (chosen.Count == size)
        {
            yield return [.. chosen];
            yield break;
        }

        for (var index = start; index <= items.Count - (size - chosen.Count); index++)
        {
            chosen.Add(items[index]);
            foreach (var selection in CombinationsFrom(items, size, index + 1, chosen))
            {
                yield return selection;
            }

            chosen.RemoveAt(chosen.Count - 1);
        }
    }
}
