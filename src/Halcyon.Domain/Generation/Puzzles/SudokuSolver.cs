namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>Reads and solves Sudoku puzzles given as text, by backtracking on the most constrained cell.</summary>
internal static class SudokuSolver
{
    /// <summary>The result of solving a puzzle.</summary>
    /// <param name="Solution">The first solution found, as 81 digits row by row; <see langword="null" /> when there is none.</param>
    /// <param name="Unique">Whether it is the only solution (always <see langword="false" /> when there is none).</param>
    public sealed record Outcome(IReadOnlyList<int>? Solution, bool Unique);

    /// <summary>Reads a puzzle.</summary>
    /// <param name="text">The grid: digits 1 to 9 for clues and <c>.</c>, <c>0</c>, <c>_</c> or <c>?</c> for empty cells, read row by row; spaces, line breaks and the <c>|</c>, <c>-</c> and <c>+</c> of a drawn grid are ignored, so the output of <c>halcyon sudoku</c> can be read back.</param>
    /// <returns>81 values, 0 for empty.</returns>
    /// <exception cref="FormatException">The text does not hold exactly 81 cells, or two clues clash in a row, column or box.</exception>
    public static IReadOnlyList<int> Parse(string text)
    {
        var cells = new List<int>();
        foreach (var letter in text.Where(letter => !char.IsWhiteSpace(letter) && letter is not ('|' or '-' or '+')))
        {
            cells.Add(letter switch
            {
                >= '1' and <= '9' => letter - '0',
                '.' or '0' or '_' or '?' => 0,
                _ => throw new FormatException($"'{letter}' is not a Sudoku cell; use 1 to 9, or . for an empty cell."),
            });
        }

        if (cells.Count != Sudoku.Cells)
        {
            throw new FormatException($"A Sudoku has {Sudoku.Cells} cells, but {cells.Count} were given.");
        }

        for (var cell = 0; cell < cells.Count; cell++)
        {
            if (cells[cell] != 0 && !Allowed(cells, cell, cells[cell]))
            {
                throw new FormatException($"The {cells[cell]} in row {(cell / 9) + 1}, column {(cell % 9) + 1} clashes with another clue.");
            }
        }

        return cells;
    }

    /// <summary>Solves a puzzle.</summary>
    /// <param name="puzzle">81 values from <see cref="Parse" />.</param>
    /// <returns>The first solution found and whether it is the only one.</returns>
    public static Outcome Solve(IReadOnlyList<int> puzzle)
    {
        var grid = puzzle.ToArray();
        var found = new List<int[]>();
        Search(grid, found);
        return new Outcome(found.Count == 0 ? null : found[0], found.Count == 1);
    }

    private static void Search(int[] grid, List<int[]> found)
    {
        var (cell, options) = MostConstrained(grid);
        if (cell < 0)
        {
            found.Add((int[])grid.Clone());
            return;
        }

        foreach (var digit in options)
        {
            grid[cell] = digit;
            Search(grid, found);
            if (found.Count > 1)
            {
                break;
            }
        }

        grid[cell] = 0;
    }

    private static (int Cell, List<int> Options) MostConstrained(int[] grid)
    {
        var best = (Cell: -1, Options: new List<int>());
        for (var cell = 0; cell < grid.Length; cell++)
        {
            if (grid[cell] != 0)
            {
                continue;
            }

            var options = Enumerable.Range(1, 9).Where(digit => Allowed(grid, cell, digit)).ToList();
            if (best.Cell < 0 || options.Count < best.Options.Count)
            {
                best = (cell, options);
            }

            if (options.Count <= 1)
            {
                break;
            }
        }

        return best;
    }

    private static bool Allowed(IReadOnlyList<int> grid, int cell, int digit)
    {
        var (row, column) = (cell / 9, cell % 9);
        for (var other = 0; other < Sudoku.Cells; other++)
        {
            var (otherRow, otherColumn) = (other / 9, other % 9);
            var sees = otherRow == row || otherColumn == column || (otherRow / 3 == row / 3 && otherColumn / 3 == column / 3);
            if (other != cell && sees && grid[other] == digit)
            {
                return false;
            }
        }

        return true;
    }
}
