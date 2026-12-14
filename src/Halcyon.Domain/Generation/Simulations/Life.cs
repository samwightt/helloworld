namespace Halcyon.Domain.Generation.Simulations;

/// <summary>
/// A generation of Conway's Game of Life on a grid whose edges wrap around (a torus). A live cell with two or three live neighbours
/// survives, a dead cell with exactly three comes alive, and every other cell is dead in the next generation.
/// </summary>
internal sealed class Life
{
    /// <summary>The fewest and most cells a grid may have along a side.</summary>
    public const int LeastSide = 3, MostSide = 100;

    /// <summary>The character drawn for a live cell.</summary>
    public const char Alive = '#';

    /// <summary>The character drawn for a dead cell.</summary>
    public const char Dead = '.';

    private readonly bool[,] _cells;

    private Life(bool[,] cells) => _cells = cells;

    /// <summary>Gets the number of columns.</summary>
    public int Width => _cells.GetLength(1);

    /// <summary>Gets the number of rows.</summary>
    public int Height => _cells.GetLength(0);

    /// <summary>Gets how many cells are alive.</summary>
    public int Population => _cells.Cast<bool>().Count(cell => cell);

    /// <summary>
    /// Makes a random first generation.
    /// </summary>
    /// <param name="width">Columns, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="height">Rows, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="density">The chance, from 0 to 1, that a cell starts alive.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The grid.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A size or the density is out of range.</exception>
    public static Life Random(int width, int height, double density, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        if (!(density is >= 0 and <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(density), density, "The density must be between 0 and 1.");
        }

        var cells = new bool[height, width];
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                cells[row, column] = random.NextDouble() < density;
            }
        }

        return new Life(cells);
    }

    /// <summary>
    /// Reads a grid from text.
    /// </summary>
    /// <param name="text">One line per row: <c>#</c> (or <c>O</c> or <c>*</c>) is a live cell and anything else a dead one; short rows are padded with dead cells.</param>
    /// <returns>The grid, as wide as the longest row but at least <see cref="LeastSide" /> square.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The text has no rows or its size is beyond <see cref="MostSide" />.</exception>
    public static Life Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rows = text.Split('\n').Select(line => line.TrimEnd('\r')).ToList();
        while (rows.Count > 0 && rows[^1].Trim().Length == 0)
        {
            rows.RemoveAt(rows.Count - 1);
        }

        if (rows.Count == 0)
        {
            throw new FormatException("The pattern has no rows.");
        }

        var width = Math.Max(LeastSide, rows.Max(row => row.Length));
        var height = Math.Max(LeastSide, rows.Count);
        if (width > MostSide || height > MostSide)
        {
            throw new FormatException($"The pattern is {width} by {height}; the most is {MostSide} by {MostSide}.");
        }

        var cells = new bool[height, width];
        for (var row = 0; row < rows.Count; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                cells[row, column] = rows[row][column] is Alive or 'O' or '*';
            }
        }

        return new Life(cells);
    }

    /// <summary>
    /// Works out the next generation.
    /// </summary>
    /// <returns>A new grid; this one is unchanged.</returns>
    public Life Next()
    {
        var next = new bool[Height, Width];
        for (var row = 0; row < Height; row++)
        {
            for (var column = 0; column < Width; column++)
            {
                var neighbours = 0;
                for (var dr = -1; dr <= 1; dr++)
                {
                    for (var dc = -1; dc <= 1; dc++)
                    {
                        if ((dr != 0 || dc != 0) && _cells[(row + dr + Height) % Height, (column + dc + Width) % Width])
                        {
                            neighbours++;
                        }
                    }
                }

                next[row, column] = neighbours == 3 || (neighbours == 2 && _cells[row, column]);
            }
        }

        return new Life(next);
    }

    /// <summary>
    /// Draws the grid.
    /// </summary>
    /// <returns>One line per row, <see cref="Alive" /> and <see cref="Dead" />, joined by <c>\n</c>.</returns>
    public string Render() =>
        string.Join('\n', Enumerable.Range(0, Height).Select(row => new string(Enumerable.Range(0, Width).Select(column => _cells[row, column] ? Alive : Dead).ToArray())));
}
