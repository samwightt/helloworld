using System.Globalization;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>The knight's tour: a chess knight visiting every square of a board exactly once.</summary>
internal static class KnightsTour
{
    /// <summary>The smallest board accepted.</summary>
    public const int MinimumSize = 1;

    /// <summary>The largest board accepted.</summary>
    public const int MaximumSize = 16;

    private const int StepBudget = 2_000_000;

    private static readonly (int Row, int Column)[] Jumps = [(-2, -1), (-2, 1), (-1, -2), (-1, 2), (1, -2), (1, 2), (2, -1), (2, 1)];

    /// <summary>Finds a tour, preferring the square with the fewest onward moves (Warnsdorff's rule) and backtracking when that dead-ends.</summary>
    /// <param name="size">The board side, <see cref="MinimumSize" /> to <see cref="MaximumSize" />.</param>
    /// <param name="startRow">The starting row, counted from 0 at the top.</param>
    /// <param name="startColumn">The starting column, counted from 0 at the left.</param>
    /// <returns>For each row, the move number (1 to size squared) on each square; or <see langword="null" /> when no tour was found within the search budget (for instance on a 4 by 4 board, which has none).</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range or the start is off the board.</exception>
    public static int[][]? Find(int size, int startRow, int startColumn)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, MinimumSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaximumSize);
        ArgumentOutOfRangeException.ThrowIfNegative(startRow);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(startRow, size);
        ArgumentOutOfRangeException.ThrowIfNegative(startColumn);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(startColumn, size);

        var board = Enumerable.Range(0, size).Select(_ => new int[size]).ToArray();
        board[startRow][startColumn] = 1;
        var budget = StepBudget;
        return Visit(board, size, startRow, startColumn, 1, ref budget) ? board : null;
    }

    /// <summary>Draws a tour as a grid of right-aligned move numbers.</summary>
    /// <param name="board">The tour from <see cref="Find" />.</param>
    /// <returns>One line per row, without a final newline.</returns>
    public static string Render(int[][] board)
    {
        var width = (board.Length * board.Length).ToString(CultureInfo.InvariantCulture).Length;
        return string.Join('\n', board.Select(row => string.Join(' ', row.Select(move => move.ToString(CultureInfo.InvariantCulture).PadLeft(width)))));
    }

    private static bool Visit(int[][] board, int size, int row, int column, int number, ref int budget)
    {
        if (number == size * size)
        {
            return true;
        }

        if (--budget < 0)
        {
            return false;
        }

        foreach (var (nextRow, nextColumn) in Onward(board, size, row, column).OrderBy(square => Onward(board, size, square.Row, square.Column).Count()))
        {
            board[nextRow][nextColumn] = number + 1;
            if (Visit(board, size, nextRow, nextColumn, number + 1, ref budget))
            {
                return true;
            }

            board[nextRow][nextColumn] = 0;
        }

        return false;
    }

    private static IEnumerable<(int Row, int Column)> Onward(int[][] board, int size, int row, int column) =>
        Jumps.Select(jump => (Row: row + jump.Row, Column: column + jump.Column))
            .Where(square => square.Row >= 0 && square.Row < size && square.Column >= 0 && square.Column < size && board[square.Row][square.Column] == 0);
}
