using Halcyon.Domain.Calculation.NumberTheory;
namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>The 0/1 knapsack problem: choose items to maximise total value without exceeding a weight capacity.</summary>
internal static class Knapsack
{
    /// <summary>The largest capacity accepted; the table stays at a few million cells.</summary>
    public const int MostCapacity = 100_000;

    /// <summary>The most items accepted.</summary>
    public const int MostItems = 100;

    /// <summary>A thing that can be packed.</summary>
    /// <param name="Name">What to call it.</param>
    /// <param name="Weight">How much capacity it uses; at least 1.</param>
    /// <param name="Value">What it is worth; at least 0.</param>
    public readonly record struct Item(string Name, int Weight, int Value);

    /// <summary>Parses an item written <c>name:weight:value</c>.</summary>
    /// <param name="text">The text, such as <c>tent:7:30</c>.</param>
    /// <returns>The item.</returns>
    /// <exception cref="FormatException">The text is not three parts, or the weight is not a positive whole number, or the value is not a whole number from zero.</exception>
    public static Item Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parts = text.Split(':');
        if (parts.Length != 3 || parts[0].Length == 0
            || !int.TryParse(parts[1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var weight) || weight < 1
            || !int.TryParse(parts[2], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            throw new FormatException($"'{text}' is not an item; write it as name:weight:value with a weight of at least 1.");
        }

        return new Item(parts[0], weight, value);
    }

    /// <summary>Finds the most valuable set of items that fits, by dynamic programming over the capacity.</summary>
    /// <param name="items">The items on offer.</param>
    /// <param name="capacity">0 to <see cref="MostCapacity" />.</param>
    /// <returns>The chosen items in the order given; when several sets tie, the one found first by the table (preferring earlier items).</returns>
    /// <exception cref="ArgumentException">There are more than <see cref="MostItems" /> items.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The capacity is out of range.</exception>
    public static IReadOnlyList<Item> Pack(IReadOnlyList<Item> items, int capacity)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(capacity, MostCapacity);
        if (items.Count > MostItems)
        {
            throw new ArgumentException($"Give at most {MostItems} items.", nameof(items));
        }

        var best = new long[items.Count + 1, capacity + 1];
        for (var index = items.Count - 1; index >= 0; index--)
        {
            for (var room = 0; room <= capacity; room++)
            {
                best[index, room] = best[index + 1, room];
                if (items[index].Weight <= room)
                {
                    best[index, room] = Math.Max(best[index, room], best[index + 1, room - items[index].Weight] + items[index].Value);
                }
            }
        }

        var chosen = new List<Item>();
        for (int index = 0, room = capacity; index < items.Count; index++)
        {
            if (best[index, room] != best[index + 1, room])
            {
                chosen.Add(items[index]);
                room -= items[index].Weight;
            }
        }

        return chosen;
    }
}
