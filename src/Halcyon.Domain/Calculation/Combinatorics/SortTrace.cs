namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>Sorts a list with a simple textbook algorithm while recording every pass, so the work can be watched and counted.</summary>
internal static class SortTrace
{
    /// <summary>The algorithms that can be traced.</summary>
    public enum Algorithm
    {
        /// <summary>Repeatedly swap neighbours that are out of order.</summary>
        Bubble,

        /// <summary>Grow a sorted prefix by inserting each next value into place.</summary>
        Insertion,

        /// <summary>Repeatedly pick the smallest remaining value and swap it to the front.</summary>
        Selection,
    }

    /// <summary>The most values traced.</summary>
    public const int MostValues = 100;

    /// <summary>The list after one pass.</summary>
    /// <param name="Note">What the pass did.</param>
    /// <param name="State">The whole list after it.</param>
    public sealed record Pass(string Note, IReadOnlyList<int> State);

    /// <summary>A finished trace.</summary>
    /// <param name="Passes">The list after each pass that changed anything, after the starting list.</param>
    /// <param name="Comparisons">How many times two values were compared.</param>
    /// <param name="Swaps">How many times two values were exchanged or a value was moved one place.</param>
    public sealed record Result(IReadOnlyList<Pass> Passes, int Comparisons, int Swaps);

    /// <summary>Sorts ascending and records the work.</summary>
    /// <param name="algorithm">The algorithm to use.</param>
    /// <param name="values">1 to <see cref="MostValues" /> values.</param>
    /// <returns>The passes and the counts; the last pass (or the input, when already sorted) is the sorted list.</returns>
    /// <exception cref="ArgumentException">There are no values or too many.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="algorithm" /> is not a defined algorithm.</exception>
    public static Result Sort(Algorithm algorithm, IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (values.Count is 0 or > MostValues)
        {
            throw new ArgumentException($"Give 1 to {MostValues} values.", nameof(values));
        }

        var list = values.ToArray();
        var passes = new List<Pass>();
        var (comparisons, swaps) = algorithm switch
        {
            Algorithm.Bubble => Bubble(list, passes),
            Algorithm.Insertion => Insertion(list, passes),
            Algorithm.Selection => Selection(list, passes),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unknown algorithm."),
        };

        return new Result(passes, comparisons, swaps);
    }

    private static (int, int) Bubble(int[] list, List<Pass> passes)
    {
        int comparisons = 0, swaps = 0;
        for (var end = list.Length - 1; end > 0; end--)
        {
            var swapped = 0;
            for (var index = 0; index < end; index++)
            {
                comparisons++;
                if (list[index] > list[index + 1])
                {
                    (list[index], list[index + 1]) = (list[index + 1], list[index]);
                    swapped++;
                }
            }

            swaps += swapped;
            if (swapped == 0)
            {
                break;
            }

            passes.Add(new Pass($"pass {passes.Count + 1}: {swapped} swap{(swapped == 1 ? string.Empty : "s")}", [.. list]));
        }

        return (comparisons, swaps);
    }

    private static (int, int) Insertion(int[] list, List<Pass> passes)
    {
        int comparisons = 0, swaps = 0;
        for (var next = 1; next < list.Length; next++)
        {
            var moved = 0;
            for (var index = next; index > 0; index--)
            {
                comparisons++;
                if (list[index - 1] <= list[index])
                {
                    break;
                }

                (list[index - 1], list[index]) = (list[index], list[index - 1]);
                moved++;
            }

            swaps += moved;
            if (moved > 0)
            {
                passes.Add(new Pass($"insert {list[next - moved]}: moved {moved} place{(moved == 1 ? string.Empty : "s")}", [.. list]));
            }
        }

        return (comparisons, swaps);
    }

    private static (int, int) Selection(int[] list, List<Pass> passes)
    {
        int comparisons = 0, swaps = 0;
        for (var start = 0; start < list.Length - 1; start++)
        {
            var smallest = start;
            for (var index = start + 1; index < list.Length; index++)
            {
                comparisons++;
                if (list[index] < list[smallest])
                {
                    smallest = index;
                }
            }

            if (smallest != start)
            {
                (list[start], list[smallest]) = (list[smallest], list[start]);
                swaps++;
                passes.Add(new Pass($"select {list[start]}: swapped into place {start + 1}", [.. list]));
            }
        }

        return (comparisons, swaps);
    }
}
