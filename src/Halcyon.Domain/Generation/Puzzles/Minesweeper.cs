using System.Text;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>A Minesweeper board: mines scattered over a grid, each other square counting the mines around it.</summary>
internal sealed class Minesweeper
{
    /// <summary>The smallest and largest side of a board.</summary>
    public const int LeastSide = 3, MostSide = 40;

    /// <summary>The mark for a mine.</summary>
    public const char Mine = '*';

    /// <summary>The mark for a square that is not yet opened.</summary>
    public const char Hidden = '#';

    private readonly bool[,] _mines;
    private readonly int[,] _counts;
    private readonly (int Row, int Column)? _opening;

    private Minesweeper(bool[,] mines, int[,] counts, (int Row, int Column)? opening)
    {
        _mines = mines;
        _counts = counts;
        _opening = opening;
    }

    /// <summary>Gets the number of columns.</summary>
    public int Width => _mines.GetLength(1);

    /// <summary>Gets the number of rows.</summary>
    public int Height => _mines.GetLength(0);

    /// <summary>Lays out a board.</summary>
    /// <param name="width">The number of columns, <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="height">The number of rows, <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="mines">How many mines, from 1 up to one fewer than the number of squares.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>A board whose opening move (a square with no mine around it, when there is one) is chosen at random.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A size or the mine count is out of range.</exception>
    public static Minesweeper Create(int width, int height, int mines, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(mines, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(mines, width * height);

        var grid = new bool[height, width];
        foreach (var square in Enumerable.Range(0, width * height).OrderBy(_ => random.Next()).Take(mines))
        {
            grid[square / width, square % width] = true;
        }

        var counts = new int[height, width];
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                counts[row, column] = Neighbours(row, column, height, width).Count(near => grid[near.Row, near.Column]);
            }
        }

        var openings = Enumerable.Range(0, width * height).Where(square => !grid[square / width, square % width] && counts[square / width, square % width] == 0).ToList();
        (int, int)? opening = null;
        if (openings.Count > 0)
        {
            var chosen = openings[random.Next(openings.Count)];
            opening = (chosen / width, chosen % width);
        }

        return new Minesweeper(grid, counts, opening);
    }

    /// <summary>Draws the board.</summary>
    /// <param name="reveal">Whether to show every square; otherwise only the region that opening on the chosen empty square would clear is shown, the rest as <see cref="Hidden" />.</param>
    /// <returns>One line per row: <see cref="Mine" /> for mines, <c>.</c> for squares with no mine around them and the count otherwise.</returns>
    public string Render(bool reveal)
    {
        var open = reveal ? null : Opened();
        var lines = new List<string>();
        for (var row = 0; row < Height; row++)
        {
            var line = new StringBuilder();
            for (var column = 0; column < Width; column++)
            {
                line.Append(open is not null && !open.Contains((row, column)) ? Hidden : Symbol(row, column));
            }

            lines.Add(line.ToString());
        }

        return string.Join('\n', lines);
    }

    private static IEnumerable<(int Row, int Column)> Neighbours(int row, int column, int height, int width)
    {
        for (var dRow = -1; dRow <= 1; dRow++)
        {
            for (var dColumn = -1; dColumn <= 1; dColumn++)
            {
                var (nextRow, nextColumn) = (row + dRow, column + dColumn);
                if ((dRow != 0 || dColumn != 0) && nextRow >= 0 && nextRow < height && nextColumn >= 0 && nextColumn < width)
                {
                    yield return (nextRow, nextColumn);
                }
            }
        }
    }

    private char Symbol(int row, int column) =>
        _mines[row, column] ? Mine : _counts[row, column] == 0 ? '.' : (char)('0' + _counts[row, column]);

    private HashSet<(int Row, int Column)> Opened()
    {
        var open = new HashSet<(int, int)>();
        if (_opening is not { } start)
        {
            return open;
        }

        var queue = new Queue<(int Row, int Column)>([start]);
        open.Add(start);
        while (queue.Count > 0)
        {
            var (row, column) = queue.Dequeue();
            if (_counts[row, column] != 0)
            {
                continue;
            }

            foreach (var near in Neighbours(row, column, Height, Width).Where(near => !_mines[near.Row, near.Column] && open.Add(near)))
            {
                queue.Enqueue(near);
            }
        }

        return open;
    }
}
