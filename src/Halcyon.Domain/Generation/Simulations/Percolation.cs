namespace Halcyon.Domain.Generation.Simulations;

/// <summary>Site percolation on a square grid: each cell is open with some probability, and water poured on the top row flows through open cells to their open neighbours. Below a critical probability of about 0.593 the water almost never reaches the bottom of a large grid; above it, it almost always does.</summary>
internal sealed class Percolation
{
    /// <summary>The critical open probability of the infinite square lattice (to the precision known).</summary>
    public const double CriticalProbability = 0.592746;

    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSize = 4;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSize = 200;

    /// <summary>The most trials in an estimate.</summary>
    public const int MostTrials = 10_000;

    private readonly bool[,] open;
    private readonly bool[,] wet;

    private Percolation(bool[,] open, bool[,] wet)
    {
        this.open = open;
        this.wet = wet;
    }

    /// <summary>Gets the grid's side.</summary>
    public int Size => open.GetLength(0);

    /// <summary>Gets a value indicating whether water reaches the bottom row, that is whether an open path joins top to bottom.</summary>
    public bool Percolates => Enumerable.Range(0, Size).Any(column => wet[Size - 1, column]);

    /// <summary>Gets the share of cells that are open.</summary>
    public double OpenShare => (double)open.Cast<bool>().Count(cell => cell) / open.Length;

    /// <summary>Gets the share of cells the water reached.</summary>
    public double WetShare => (double)wet.Cast<bool>().Count(cell => cell) / wet.Length;

    /// <summary>Opens cells at random and floods from the top.</summary>
    /// <param name="size">The side of the grid, <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="probability">The chance each cell is open, from 0 to 1.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The flooded grid.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static Percolation Generate(int size, double probability, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        ArgumentOutOfRangeException.ThrowIfNegative(probability);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(probability, 1);
        var open = new bool[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                open[row, column] = random.NextDouble() < probability;
            }
        }

        return new Percolation(open, Flood(open));
    }

    /// <summary>Estimates the chance that a grid percolates by generating many.</summary>
    /// <param name="size">The side of the grid.</param>
    /// <param name="probability">The chance each cell is open.</param>
    /// <param name="trials">How many grids to try, 1 to <see cref="MostTrials" />.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The share of grids that percolated, 0 to 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static double CrossingChance(int size, double probability, int trials, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(trials, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trials, MostTrials);
        return (double)Enumerable.Range(0, trials).Count(_ => Generate(size, probability, random).Percolates) / trials;
    }

    /// <summary>Draws the grid: <c>#</c> for open cells the water reached, <c>o</c> for open cells it did not, and <c>.</c> for blocked cells.</summary>
    /// <returns>One line per row.</returns>
    public IReadOnlyList<string> Render() =>
        [.. Enumerable.Range(0, Size).Select(row => new string([.. Enumerable.Range(0, Size).Select(column => wet[row, column] ? '#' : open[row, column] ? 'o' : '.')]))];

    private static bool[,] Flood(bool[,] open)
    {
        var size = open.GetLength(0);
        var wet = new bool[size, size];
        var stack = new Stack<(int Row, int Column)>();
        for (var column = 0; column < size; column++)
        {
            if (open[0, column])
            {
                wet[0, column] = true;
                stack.Push((0, column));
            }
        }

        while (stack.Count > 0)
        {
            var (row, column) = stack.Pop();
            foreach (var (dr, dc) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int r = row + dr, c = column + dc;
                if (r >= 0 && r < size && c >= 0 && c < size && open[r, c] && !wet[r, c])
                {
                    wet[r, c] = true;
                    stack.Push((r, c));
                }
            }
        }

        return wet;
    }
}
