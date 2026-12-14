namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>Lights Out: pressing a cell flips it and its four neighbours, and the goal is to switch every light off. Solved with linear algebra over the two-element field.</summary>
internal static class LightsOut
{
    /// <summary>The smallest board side.</summary>
    public const int LeastSize = 2;

    /// <summary>The largest board side.</summary>
    public const int MostSize = 12;

    /// <summary>Makes a solvable puzzle by pressing random cells on a dark board.</summary>
    /// <param name="size"><see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The board, <see langword="true" /> where a light is on.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is out of range.</exception>
    public static bool[,] Random(int size, Random random)
    {
        CheckSize(size);
        var board = new bool[size, size];
        for (var press = 0; press < size * size; press++)
        {
            if (random.Next(2) == 1)
            {
                Press(board, press / size, press % size);
            }
        }

        return board;
    }

    /// <summary>Flips a cell and its neighbours.</summary>
    /// <param name="board">The board, changed in place.</param>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    public static void Press(bool[,] board, int row, int column)
    {
        ArgumentNullException.ThrowIfNull(board);
        foreach (var (r, c) in new[] { (row, column), (row - 1, column), (row + 1, column), (row, column - 1), (row, column + 1) })
        {
            if (r >= 0 && c >= 0 && r < board.GetLength(0) && c < board.GetLength(1))
            {
                board[r, c] = !board[r, c];
            }
        }
    }

    /// <summary>Reads a board from rows of text.</summary>
    /// <param name="text">Rows separated by <c>/</c> or whitespace; <c>#</c>, <c>1</c> and <c>*</c> are lights on, <c>.</c>, <c>0</c> and <c>-</c> are off.</param>
    /// <returns>The board.</returns>
    /// <exception cref="FormatException">The board is not a square of known characters.</exception>
    public static bool[,] Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rows = text.Split(['/', ' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries);
        if (rows.Length is < LeastSize or > MostSize || rows.Any(row => row.Length != rows.Length))
        {
            throw new FormatException($"A board is a square of {LeastSize} to {MostSize} rows, each as long as there are rows (for example '#../.#./..#').");
        }

        var board = new bool[rows.Length, rows.Length];
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows.Length; column++)
            {
                board[row, column] = rows[row][column] switch
                {
                    '#' or '1' or '*' => true,
                    '.' or '0' or '-' => false,
                    var other => throw new FormatException($"'{other}' is not a board character; use # for a light and . for dark."),
                };
            }
        }

        return board;
    }

    /// <summary>Draws a board, optionally marking the cells to press.</summary>
    /// <param name="board">The board.</param>
    /// <param name="presses">Cells to mark with <c>X</c>, or <see langword="null" />.</param>
    /// <returns>One line per row; lights are <c>#</c>, dark cells <c>.</c>, and pressed cells <c>X</c>.</returns>
    public static IReadOnlyList<string> Render(bool[,] board, bool[,]? presses = null)
    {
        ArgumentNullException.ThrowIfNull(board);
        return [.. Enumerable.Range(0, board.GetLength(0)).Select(row => new string([.. Enumerable.Range(0, board.GetLength(1)).Select(column =>
            presses is not null && presses[row, column] ? 'X' : board[row, column] ? '#' : '.')]))];
    }

    /// <summary>Finds the fewest presses that switch every light off.</summary>
    /// <param name="board">The board.</param>
    /// <returns>The cells to press (each at most once, in any order), or <see langword="null" /> if the board cannot be solved.</returns>
    public static bool[,]? Solve(bool[,] board)
    {
        ArgumentNullException.ThrowIfNull(board);
        var size = board.GetLength(0);
        var count = size * size;
        var matrix = new bool[count, count + 1];
        for (var cell = 0; cell < count; cell++)
        {
            matrix[cell, count] = board[cell / size, cell % size];
            var probe = new bool[size, size];
            Press(probe, cell / size, cell % size);
            for (var other = 0; other < count; other++)
            {
                matrix[other, cell] = probe[other / size, other % size];
            }
        }

        var pivots = Reduce(matrix, count);
        if (Enumerable.Range(pivots.Count, count - pivots.Count).Any(row => matrix[row, count]))
        {
            return null;
        }

        var free = Enumerable.Range(0, count).Except(pivots).ToList();
        var particular = new bool[count];
        for (var row = 0; row < pivots.Count; row++)
        {
            particular[pivots[row]] = matrix[row, count];
        }

        var basis = free.Select(column =>
        {
            var vector = new bool[count];
            vector[column] = true;
            for (var row = 0; row < pivots.Count; row++)
            {
                vector[pivots[row]] = matrix[row, column];
            }

            return vector;
        }).ToList();

        var best = particular;
        for (var mask = 1; mask < 1 << basis.Count; mask++)
        {
            var candidate = (bool[])particular.Clone();
            for (var index = 0; index < basis.Count; index++)
            {
                if ((mask >> index & 1) == 1)
                {
                    for (var cell = 0; cell < count; cell++)
                    {
                        candidate[cell] ^= basis[index][cell];
                    }
                }
            }

            if (candidate.Count(pressed => pressed) < best.Count(pressed => pressed))
            {
                best = candidate;
            }
        }

        var result = new bool[size, size];
        for (var cell = 0; cell < count; cell++)
        {
            result[cell / size, cell % size] = best[cell];
        }

        return result;
    }

    private static List<int> Reduce(bool[,] matrix, int count)
    {
        var pivots = new List<int>();
        var row = 0;
        for (var column = 0; column < count && row < count; column++)
        {
            var found = Enumerable.Range(row, count - row).Cast<int?>().FirstOrDefault(candidate => matrix[candidate!.Value, column]);
            if (found is null)
            {
                continue;
            }

            for (var k = 0; k <= count; k++)
            {
                (matrix[row, k], matrix[found.Value, k]) = (matrix[found.Value, k], matrix[row, k]);
            }

            for (var other = 0; other < count; other++)
            {
                if (other != row && matrix[other, column])
                {
                    for (var k = 0; k <= count; k++)
                    {
                        matrix[other, k] ^= matrix[row, k];
                    }
                }
            }

            pivots.Add(column);
            row++;
        }

        return pivots;
    }

    private static void CheckSize(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
    }
}
