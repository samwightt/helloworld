namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The bifurcation diagram of the logistic map x → r·x·(1 − x): for each growth rate r the long-run values the population settles on, which split from one value to two, four, … and into chaos as r grows.</summary>
internal sealed class BifurcationDiagram
{
    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSide = 8;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSide = 200;

    /// <summary>The most iterations per column, discarded or recorded.</summary>
    public const int MostIterations = 100_000;

    /// <summary>The largest growth rate for which the map stays within 0 to 1.</summary>
    public const double MostRate = 4;

    private const string Shades = " .:+*#@";

    private BifurcationDiagram(int[,] visits, double from, double to) => (Visits, From, To) = (visits, from, to);

    /// <summary>Gets how many recorded values fell in each cell, by row (top is population 1) then column (left is the lowest rate).</summary>
    public int[,] Visits { get; }

    /// <summary>Gets the growth rate of the leftmost column.</summary>
    public double From { get; }

    /// <summary>Gets the growth rate of the rightmost column.</summary>
    public double To { get; }

    /// <summary>Iterates the map for every column's growth rate.</summary>
    /// <param name="from">The lowest growth rate (0 to 4).</param>
    /// <param name="to">The highest growth rate (above <paramref name="from" />, at most 4).</param>
    /// <param name="width">The number of growth rates, one per column.</param>
    /// <param name="height">The rows the population range 0 to 1 is cut into.</param>
    /// <param name="settle">Iterations discarded so the population reaches its long-run behaviour.</param>
    /// <param name="record">Iterations recorded after settling.</param>
    /// <returns>The visit counts.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range or <paramref name="to" /> does not exceed <paramref name="from" />.</exception>
    public static BifurcationDiagram Compute(double from, double to, int width, int height, int settle, int record)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(from, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(to, MostRate);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(to, from);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        ArgumentOutOfRangeException.ThrowIfNegative(settle);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(settle, MostIterations);
        ArgumentOutOfRangeException.ThrowIfLessThan(record, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(record, MostIterations);
        var visits = new int[height, width];
        for (var column = 0; column < width; column++)
        {
            var rate = from + (to - from) * column / (width - 1);
            var x = 0.5;
            for (var step = -settle; step < record; step++)
            {
                x = rate * x * (1 - x);
                if (step >= 0)
                {
                    visits[Math.Min(height - 1, (int)((1 - x) * height)), column]++;
                }
            }
        }

        return new BifurcationDiagram(visits, from, to);
    }

    /// <summary>Counts the distinct values the population settles on at a growth rate, which is the period of its cycle (1, 2, 4, …; 0 when none repeats, as in chaos).</summary>
    /// <param name="rate">The growth rate, 0 to 4.</param>
    /// <param name="maxPeriod">The longest cycle to look for.</param>
    /// <returns>The period, or 0 if no cycle up to <paramref name="maxPeriod" /> was found.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static int Period(double rate, int maxPeriod = 64)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rate, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rate, MostRate);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxPeriod, 1);
        var x = 0.5;
        for (var step = 0; step < 20_000; step++)
        {
            x = rate * x * (1 - x);
        }

        var start = x;
        for (var period = 1; period <= maxPeriod; period++)
        {
            x = rate * x * (1 - x);
            if (Math.Abs(x - start) < 1e-7)
            {
                return period;
            }
        }

        return 0;
    }

    /// <summary>Draws the diagram, denser cells darker.</summary>
    /// <returns>One line per row; unvisited cells are spaces and busier ones use <c>.:+*#@</c> by their share of the busiest cell.</returns>
    public IReadOnlyList<string> Render()
    {
        var busiest = Math.Max(1, Visits.Cast<int>().Max());
        var lines = new List<string>();
        for (var y = 0; y < Visits.GetLength(0); y++)
        {
            var line = new char[Visits.GetLength(1)];
            for (var x = 0; x < line.Length; x++)
            {
                var count = Visits[y, x];
                line[x] = count == 0 ? ' ' : Shades[1 + Math.Min(Shades.Length - 2, (count - 1) * (Shades.Length - 1) / busiest)];
            }

            lines.Add(new string(line).TrimEnd());
        }

        return lines;
    }
}
