using System.Text;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>
/// A 9x9 Sudoku puzzle with exactly one solution, made by filling a random complete grid and then blanking cells one at a
/// time for as long as the solution stays unique.
/// </summary>
internal sealed class Sudoku
{
    /// <summary>The fewest and most clues a puzzle may be asked to keep.</summary>
    public const int LeastClues = 22, MostClues = 81;

    /// <summary>The number of cells in a grid.</summary>
    public const int Cells = 81;

    private Sudoku(int[] puzzle, int[] solution)
    {
        Puzzle = puzzle;
        Solution = solution;
    }

    /// <summary>Gets the puzzle, row by row, with 0 for an empty cell.</summary>
    public IReadOnlyList<int> Puzzle { get; }

    /// <summary>Gets the complete solution, row by row.</summary>
    public IReadOnlyList<int> Solution { get; }

    /// <summary>Gets how many cells the puzzle gives.</summary>
    public int Clues => Puzzle.Count(cell => cell != 0);

    /// <summary>
    /// Makes a puzzle.
    /// </summary>
    /// <param name="clues">How many cells to keep, from <see cref="LeastClues" /> to <see cref="MostClues" />. The puzzle may keep a few more when blanking more would make the solution ambiguous.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The puzzle and its unique solution.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="clues" /> is out of range.</exception>
    public static Sudoku Create(int clues, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(clues, LeastClues);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(clues, MostClues);

        var solution = new int[Cells];
        Fill(solution, random);
        var puzzle = (int[])solution.Clone();
        var order = Enumerable.Range(0, Cells).OrderBy(_ => random.Next()).ToList();
        var kept = Cells;
        foreach (var cell in order)
        {
            if (kept <= clues)
            {
                break;
            }

            var digit = puzzle[cell];
            puzzle[cell] = 0;
            if (CountSolutions(puzzle, 2) == 1)
            {
                kept--;
            }
            else
            {
                puzzle[cell] = digit;
            }
        }

        return new Sudoku(puzzle, solution);
    }

    /// <summary>
    /// Draws a grid.
    /// </summary>
    /// <param name="cells">81 digits row by row, 0 for empty.</param>
    /// <returns>Eleven lines: digits separated by spaces, empty cells as dots, boxes divided by <c>|</c> and dashes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="cells" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="cells" /> does not hold 81 values from 0 to 9.</exception>
    public static string Render(IReadOnlyList<int> cells)
    {
        ArgumentNullException.ThrowIfNull(cells);
        if (cells.Count != Cells || cells.Any(cell => cell is < 0 or > 9))
        {
            throw new ArgumentException("A grid needs 81 values from 0 to 9.", nameof(cells));
        }

        var lines = new List<string>();
        for (var row = 0; row < 9; row++)
        {
            if (row is 3 or 6)
            {
                lines.Add("------+-------+------");
            }

            var line = new StringBuilder();
            for (var column = 0; column < 9; column++)
            {
                if (column is 3 or 6)
                {
                    line.Append("| ");
                }

                var cell = cells[(row * 9) + column];
                line.Append(cell == 0 ? '.' : (char)('0' + cell));
                if (column < 8)
                {
                    line.Append(' ');
                }
            }

            lines.Add(line.ToString());
        }

        return string.Join('\n', lines);
    }

    private static bool Fill(int[] grid, Random random)
    {
        var cell = Array.IndexOf(grid, 0);
        if (cell < 0)
        {
            return true;
        }

        foreach (var digit in Enumerable.Range(1, 9).OrderBy(_ => random.Next()))
        {
            if (Allowed(grid, cell, digit))
            {
                grid[cell] = digit;
                if (Fill(grid, random))
                {
                    return true;
                }

                grid[cell] = 0;
            }
        }

        return false;
    }

    /// <summary>
    /// Counts the ways a grid can be completed, giving up once <paramref name="limit" /> are found.
    /// </summary>
    /// <param name="grid">81 digits row by row, 0 for empty; it is restored before returning.</param>
    /// <param name="limit">The count at which to stop looking.</param>
    /// <returns>The number of solutions, at most <paramref name="limit" />; 0 when the grid cannot be completed.</returns>
    internal static int CountSolutions(int[] grid, int limit)
    {
        // Pick the empty cell with the fewest candidates; none left means a solution, no candidates means a dead end.
        var best = -1;
        var bestCount = 10;
        for (var cell = 0; cell < Cells; cell++)
        {
            if (grid[cell] != 0)
            {
                continue;
            }

            var count = 0;
            for (var digit = 1; digit <= 9; digit++)
            {
                if (Allowed(grid, cell, digit))
                {
                    count++;
                }
            }

            if (count < bestCount)
            {
                (best, bestCount) = (cell, count);
            }
        }

        if (best < 0)
        {
            return 1;
        }

        var found = 0;
        for (var digit = 1; digit <= 9 && found < limit; digit++)
        {
            if (Allowed(grid, best, digit))
            {
                grid[best] = digit;
                found += CountSolutions(grid, limit - found);
                grid[best] = 0;
            }
        }

        return found;
    }

    private static bool Allowed(int[] grid, int cell, int digit)
    {
        var row = cell / 9;
        var column = cell % 9;
        for (var index = 0; index < 9; index++)
        {
            if (grid[(row * 9) + index] == digit || grid[(index * 9) + column] == digit)
            {
                return false;
            }
        }

        var boxRow = row / 3 * 3;
        var boxColumn = column / 3 * 3;
        for (var r = boxRow; r < boxRow + 3; r++)
        {
            for (var c = boxColumn; c < boxColumn + 3; c++)
            {
                if (grid[(r * 9) + c] == digit)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
