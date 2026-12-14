namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>The n-queens puzzle: place n queens on an n-by-n chessboard so that none attacks another.</summary>
internal static class NQueens
{
    /// <summary>The smallest board that is solved (1 is trivial and 2 and 3 have no solutions, so they are allowed but report none).</summary>
    public const int MinimumSize = 1;

    /// <summary>The largest board; 12 has 14,200 solutions, which are counted in a fraction of a second.</summary>
    public const int MaximumSize = 12;

    /// <summary>Counts every solution.</summary>
    /// <param name="size">The board side, <see cref="MinimumSize" /> to <see cref="MaximumSize" />.</param>
    /// <returns>The number of ways to place the queens (1, 0, 0, 2, 10, 4, 40, 92, ... for sizes 1, 2, 3, ...).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is out of range.</exception>
    public static long Count(int size)
    {
        Validate(size);
        return Solutions(size, 0, 0, 0, 0, []).LongCount();
    }

    /// <summary>Finds one solution.</summary>
    /// <param name="size">The board side, <see cref="MinimumSize" /> to <see cref="MaximumSize" />.</param>
    /// <param name="index">Which solution to find, counting from 0 in order of the queens' columns row by row.</param>
    /// <returns>For each row top to bottom, the column of its queen; or <see langword="null" /> when there are not that many solutions. The search stops as soon as the solution is found.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is out of range or <paramref name="index" /> is negative.</exception>
    public static IReadOnlyList<int>? Solution(int size, long index)
    {
        Validate(size);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        return Solutions(size, 0, 0, 0, 0, []).Skip(checked((int)Math.Min(index, int.MaxValue))).FirstOrDefault();
    }

    /// <summary>Draws a board.</summary>
    /// <param name="solution">The column of the queen in each row.</param>
    /// <param name="queen">The character for a queen.</param>
    /// <param name="empty">The character for an empty square.</param>
    /// <returns>One line per row, squares separated by spaces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="solution" /> is <see langword="null" />.</exception>
    public static string Render(IReadOnlyList<int> solution, char queen, char empty)
    {
        ArgumentNullException.ThrowIfNull(solution);
        return string.Join('\n', solution.Select(column => string.Join(' ', Enumerable.Range(0, solution.Count).Select(c => c == column ? queen : empty))));
    }

    private static void Validate(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, MinimumSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaximumSize);
    }

    private static IEnumerable<int[]> Solutions(int size, int row, int columns, int diagonalsDown, int diagonalsUp, List<int> placement)
    {
        if (row == size)
        {
            yield return placement.ToArray();
            yield break;
        }

        for (var column = 0; column < size; column++)
        {
            var down = 1 << (row - column + size);
            var up = 1 << (row + column);
            if ((columns & (1 << column)) != 0 || (diagonalsDown & down) != 0 || (diagonalsUp & up) != 0)
            {
                continue;
            }

            placement.Add(column);
            foreach (var solution in Solutions(size, row + 1, columns | (1 << column), diagonalsDown | down, diagonalsUp | up, placement))
            {
                yield return solution;
            }

            placement.RemoveAt(placement.Count - 1);
        }
    }
}
