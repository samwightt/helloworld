using System.Text;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>A nonogram (picture-cross) puzzle: a hidden picture of filled cells, described only by the lengths of the runs in each row and column.</summary>
internal sealed class Nonogram
{
    /// <summary>The smallest side of a puzzle.</summary>
    public const int MinimumSide = 2;

    /// <summary>The largest side of a puzzle.</summary>
    public const int MaximumSide = 30;

    private readonly bool[,] _cells;

    private Nonogram(bool[,] cells) => _cells = cells;

    /// <summary>The number of columns.</summary>
    public int Width => _cells.GetLength(1);

    /// <summary>The number of rows.</summary>
    public int Height => _cells.GetLength(0);

    /// <summary>Makes a random picture.</summary>
    /// <param name="width">The number of columns, <see cref="MinimumSide" /> to <see cref="MaximumSide" />.</param>
    /// <param name="height">The number of rows, <see cref="MinimumSide" /> to <see cref="MaximumSide" />.</param>
    /// <param name="density">The chance, from 0 to 1, that a cell is filled.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The puzzle.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A side or the density is out of range.</exception>
    public static Nonogram Random(int width, int height, double density, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, MinimumSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MaximumSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, MinimumSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MaximumSide);
        if (!(density is >= 0 and <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(density), density, "The density must be from 0 to 1.");
        }

        var cells = new bool[height, width];
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                cells[row, column] = random.NextDouble() < density;
            }
        }

        return new Nonogram(cells);
    }

    /// <summary>Makes a puzzle from a given picture.</summary>
    /// <param name="rows">The picture, one string per row of equal length, where <c>#</c> is a filled cell and anything else is empty.</param>
    /// <returns>The puzzle.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rows" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">The picture is ragged or outside the size limits.</exception>
    public static Nonogram FromPicture(IReadOnlyList<string> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (rows.Count is < MinimumSide or > MaximumSide || rows.Any(row => row.Length != rows[0].Length) || rows[0].Length is < MinimumSide or > MaximumSide)
        {
            throw new ArgumentException($"A picture needs equal-length rows, {MinimumSide} to {MaximumSide} of them and {MinimumSide} to {MaximumSide} wide.", nameof(rows));
        }

        var cells = new bool[rows.Count, rows[0].Length];
        for (var row = 0; row < rows.Count; row++)
        {
            for (var column = 0; column < rows[0].Length; column++)
            {
                cells[row, column] = rows[row][column] == '#';
            }
        }

        return new Nonogram(cells);
    }

    /// <summary>Lists the run lengths of each row.</summary>
    /// <returns>For each row top to bottom, its runs of filled cells from left to right; an empty row is <c>0</c>.</returns>
    public IReadOnlyList<IReadOnlyList<int>> RowClues() =>
        Enumerable.Range(0, Height).Select(row => Runs(Enumerable.Range(0, Width).Select(column => _cells[row, column]))).ToArray();

    /// <summary>Lists the run lengths of each column.</summary>
    /// <returns>For each column left to right, its runs of filled cells from top to bottom; an empty column is <c>0</c>.</returns>
    public IReadOnlyList<IReadOnlyList<int>> ColumnClues() =>
        Enumerable.Range(0, Width).Select(column => Runs(Enumerable.Range(0, Height).Select(row => _cells[row, column]))).ToArray();

    /// <summary>Draws the puzzle.</summary>
    /// <param name="showSolution"><see langword="true" /> to fill in the picture, <see langword="false" /> to leave the grid blank.</param>
    /// <returns>The column clues above the grid and the row clues to its left, as lines joined by new lines.</returns>
    public string Render(bool showSolution)
    {
        var rowClues = RowClues().Select(clue => string.Join(' ', clue)).ToArray();
        var columnClues = ColumnClues();
        var left = rowClues.Max(clue => clue.Length);
        var depth = columnClues.Max(clue => clue.Count);
        var lines = new List<string>();
        for (var level = 0; level < depth; level++)
        {
            var line = new StringBuilder(new string(' ', left + 2));
            foreach (var clue in columnClues)
            {
                var index = level - (depth - clue.Count);
                line.Append(index >= 0 ? clue[index].ToString().PadLeft(3) : "   ");
            }

            lines.Add(line.ToString().TrimEnd());
        }

        lines.Add(new string(' ', left + 1) + "+" + new string('-', Width * 3));
        for (var row = 0; row < Height; row++)
        {
            var line = new StringBuilder(rowClues[row].PadLeft(left) + " |");
            for (var column = 0; column < Width; column++)
            {
                line.Append(showSolution && _cells[row, column] ? " # " : " . ");
            }

            lines.Add(line.ToString().TrimEnd());
        }

        return string.Join('\n', lines);
    }

    private static IReadOnlyList<int> Runs(IEnumerable<bool> line)
    {
        var runs = new List<int>();
        var length = 0;
        foreach (var filled in line)
        {
            if (filled)
            {
                length++;
            }
            else if (length > 0)
            {
                runs.Add(length);
                length = 0;
            }
        }

        if (length > 0)
        {
            runs.Add(length);
        }

        return runs.Count == 0 ? [0] : runs;
    }
}
