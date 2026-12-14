namespace Halcyon.Domain.Generation.Simulations;

/// <summary>Schelling's model of segregation: two kinds of residents live on a wrapping grid with some empty cells, and a resident is content if at least a given share of the occupied cells around it hold their own kind. Discontented residents move to random empty cells. Even a mild preference to have some neighbours like oneself drives the whole grid into segregated neighbourhoods.</summary>
internal sealed class SchellingModel
{
    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSize = 5;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSize = 150;

    /// <summary>The most rounds that may be run.</summary>
    public const int MostRounds = 5000;

    private readonly int[,] cells;
    private readonly Random random;

    private SchellingModel(int[,] cells, Random random)
    {
        this.cells = cells;
        this.random = random;
    }

    /// <summary>Gets the grid's side.</summary>
    public int Size => cells.GetLength(0);

    /// <summary>Gets how many residents there are.</summary>
    public int Residents => cells.Cast<int>().Count(cell => cell != 0);

    /// <summary>Gets the share of residents who are content (those with no occupied neighbours count as content).</summary>
    /// <param name="tolerance">The wanted share of like neighbours, 0 to 1.</param>
    /// <returns>The share of content residents, 0 to 1.</returns>
    public double ContentShare(double tolerance) => (double)Enumerable.Range(0, Size * Size).Count(i => Cell(i) != 0 && IsContent(i / Size, i % Size, tolerance)) / Residents;

    /// <summary>Gets the average, over residents with at least one neighbour, of the share of their neighbours who are their own kind: about 0.5 when the kinds are mixed at random and near 1 when fully segregated.</summary>
    public double Segregation
    {
        get
        {
            var shares = new List<double>();
            for (var row = 0; row < Size; row++)
            {
                for (var column = 0; column < Size; column++)
                {
                    if (cells[row, column] != 0 && Neighbours(row, column) is var (like, occupied) && occupied > 0)
                    {
                        shares.Add((double)like / occupied);
                    }
                }
            }

            return shares.Count == 0 ? 1 : shares.Average();
        }
    }

    /// <summary>Scatters residents at random.</summary>
    /// <param name="size">The side of the grid, <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="vacancy">The share of cells left empty, from 0.02 to 0.9.</param>
    /// <param name="random">The source of placement and of every later move.</param>
    /// <returns>The model; the two kinds are equally likely.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static SchellingModel Create(int size, double vacancy, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(vacancy, 0.02);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(vacancy, 0.9);
        var cells = new int[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                cells[row, column] = random.NextDouble() < vacancy ? 0 : random.Next(2) + 1;
            }
        }

        return new SchellingModel(cells, random);
    }

    /// <summary>Runs rounds in which every discontented resident, in random order, moves to a random empty cell, stopping early when everyone is content.</summary>
    /// <param name="rounds">The most rounds, 0 to <see cref="MostRounds" />.</param>
    /// <param name="tolerance">The wanted share of like neighbours, 0 to 1.</param>
    /// <returns>How many rounds were run (fewer than <paramref name="rounds" /> when everyone became content).</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public int Run(int rounds, double tolerance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rounds);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rounds, MostRounds);
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(tolerance, 1);
        for (var round = 0; round < rounds; round++)
        {
            var unhappy = Enumerable.Range(0, Size * Size).Where(i => Cell(i) != 0 && !IsContent(i / Size, i % Size, tolerance)).OrderBy(_ => random.Next()).ToList();
            if (unhappy.Count == 0)
            {
                return round;
            }

            var empty = Enumerable.Range(0, Size * Size).Where(i => Cell(i) == 0).ToList();
            foreach (var from in unhappy)
            {
                if (empty.Count == 0)
                {
                    return round + 1;
                }

                var choice = random.Next(empty.Count);
                var to = empty[choice];
                cells[to / Size, to % Size] = Cell(from);
                cells[from / Size, from % Size] = 0;
                empty[choice] = from;
            }
        }

        return rounds;
    }

    /// <summary>Draws the grid, the kinds as <c>X</c> and <c>O</c> and empty cells as <c>.</c>.</summary>
    /// <returns>One line per row.</returns>
    public IReadOnlyList<string> Render() =>
        [.. Enumerable.Range(0, Size).Select(row => new string([.. Enumerable.Range(0, Size).Select(column => cells[row, column] switch { 1 => 'X', 2 => 'O', _ => '.' })]))];

    private int Cell(int index) => cells[index / Size, index % Size];

    private bool IsContent(int row, int column, double tolerance)
    {
        var (like, occupied) = Neighbours(row, column);
        return occupied == 0 || (double)like / occupied >= tolerance;
    }

    private (int Like, int Occupied) Neighbours(int row, int column)
    {
        int like = 0, occupied = 0;
        for (var dr = -1; dr <= 1; dr++)
        {
            for (var dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0)
                {
                    continue;
                }

                var other = cells[(row + dr + Size) % Size, (column + dc + Size) % Size];
                if (other != 0)
                {
                    occupied++;
                    like += other == cells[row, column] ? 1 : 0;
                }
            }
        }

        return (like, occupied);
    }
}
