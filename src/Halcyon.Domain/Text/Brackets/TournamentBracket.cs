namespace Halcyon.Domain.Text.Brackets;

/// <summary>Draws a single-elimination tournament bracket for a list of entrants.</summary>
internal static class TournamentBracket
{
    /// <summary>The fewest entrants a bracket needs.</summary>
    public const int MinimumEntrants = 2;

    /// <summary>The most entrants a bracket may have.</summary>
    public const int MaximumEntrants = 64;

    /// <summary>The label shown for an empty slot.</summary>
    public const string Bye = "(bye)";

    /// <summary>Lists the first-round slots of a standard seeded bracket.</summary>
    /// <param name="size">The number of slots, a power of two of at least 1.</param>
    /// <returns>The seed (1-based) in each slot from top to bottom, arranged so the top seeds meet as late as possible.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is not a power of two.</exception>
    public static IReadOnlyList<int> SeedOrder(int size)
    {
        if (size < 1 || (size & (size - 1)) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "The size must be a power of two.");
        }

        var order = new List<int> { 1 };
        while (order.Count < size)
        {
            var total = order.Count * 2 + 1;
            order = order.SelectMany(seed => new[] { seed, total - seed }).ToList();
        }

        return order;
    }

    /// <summary>Draws the bracket.</summary>
    /// <param name="entrants">The entrants in seed order (the first is the top seed); with fewer than a power of two, the top seeds get byes.</param>
    /// <returns>The drawing, one string per row, without trailing spaces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="entrants" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">There are fewer than <see cref="MinimumEntrants" /> or more than <see cref="MaximumEntrants" /> entrants.</exception>
    public static IReadOnlyList<string> Render(IReadOnlyList<string> entrants)
    {
        ArgumentNullException.ThrowIfNull(entrants);
        if (entrants.Count is < MinimumEntrants or > MaximumEntrants)
        {
            throw new ArgumentException($"A bracket needs {MinimumEntrants} to {MaximumEntrants} entrants, not {entrants.Count}.", nameof(entrants));
        }

        var size = 1;
        var rounds = 0;
        while (size < entrants.Count)
        {
            size *= 2;
            rounds++;
        }

        var labels = SeedOrder(size).Select(seed => seed <= entrants.Count ? entrants[seed - 1] : Bye).ToArray();
        var labelWidth = labels.Max(label => label.Length);
        var grid = Enumerable.Range(0, size * 2 - 1).Select(_ => Enumerable.Repeat(' ', labelWidth + 4 * rounds + 3).ToArray()).ToArray();
        for (var slot = 0; slot < size; slot++)
        {
            labels[slot].CopyTo(0, grid[slot * 2], 0, labels[slot].Length);
        }

        var rows = Enumerable.Range(0, size).Select(slot => slot * 2).ToArray();
        var from = labelWidth + 1;
        for (var round = 1; round <= rounds; round++)
        {
            var column = labelWidth + 3 + 4 * (round - 1);
            var next = new int[rows.Length / 2];
            for (var match = 0; match < next.Length; match++)
            {
                next[match] = DrawMatch(grid, rows[match * 2], rows[match * 2 + 1], from, column);
            }

            rows = next;
            from = column + 1;
        }

        Fill(grid[rows[0]], from, from + 3);
        return grid.Select(row => new string(row).TrimEnd()).ToArray();
    }

    private static int DrawMatch(char[][] grid, int top, int bottom, int from, int column)
    {
        var middle = (top + bottom) / 2;
        Fill(grid[top], from, column);
        Fill(grid[bottom], from, column);
        grid[top][column] = '┐';
        grid[bottom][column] = '┘';
        for (var row = top + 1; row < bottom; row++)
        {
            grid[row][column] = '│';
        }

        grid[middle][column] = '├';
        return middle;
    }

    private static void Fill(char[] row, int from, int to)
    {
        for (var column = from; column < to; column++)
        {
            row[column] = '─';
        }
    }
}
