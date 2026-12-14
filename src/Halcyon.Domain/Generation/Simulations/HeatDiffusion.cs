namespace Halcyon.Domain.Generation.Simulations;

/// <summary>What happens at the edges of a heated plate.</summary>
internal enum PlateEdge
{
    /// <summary>The edges are held at zero, so heat drains away.</summary>
    Cold,

    /// <summary>The edges let no heat out, so the total heat is conserved and the plate evens out.</summary>
    Insulated,
}

/// <summary>Heat spreading across a square plate: a few hot spots diffuse by the explicit finite-difference form of the heat equation, each cell moving towards the average of its four neighbours.</summary>
internal sealed class HeatDiffusion
{
    /// <summary>The smallest side of the plate.</summary>
    public const int LeastSize = 5;

    /// <summary>The largest side of the plate.</summary>
    public const int MostSize = 150;

    /// <summary>The most steps that may be run in one call.</summary>
    public const int MostSteps = 100_000;

    /// <summary>The most hot spots.</summary>
    public const int MostSpots = 50;

    private const string Shades = " .:-=+*#%@";
    private const double Rate = 0.2;

    private readonly double[,] heat;
    private readonly PlateEdge edge;

    private HeatDiffusion(double[,] heat, PlateEdge edge)
    {
        this.heat = heat;
        this.edge = edge;
    }

    /// <summary>Gets the plate's side.</summary>
    public int Size => heat.GetLength(0);

    /// <summary>Gets the total heat on the plate.</summary>
    public double Total => heat.Cast<double>().Sum();

    /// <summary>Gets the highest temperature anywhere.</summary>
    public double Peak => heat.Cast<double>().Max();

    /// <summary>Gets the temperature at a cell.</summary>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <returns>The temperature.</returns>
    public double At(int row, int column) => heat[row, column];

    /// <summary>Heats random single cells to temperature 100.</summary>
    /// <param name="size">The side of the plate, <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="spots">How many hot spots, 1 to <see cref="MostSpots" />.</param>
    /// <param name="edge">What the edges do.</param>
    /// <param name="random">The source of positions.</param>
    /// <returns>The plate at time zero.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static HeatDiffusion Heat(int size, int spots, PlateEdge edge, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(spots, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(spots, MostSpots);
        var heat = new double[size, size];
        for (var spot = 0; spot < spots; spot++)
        {
            heat[random.Next(1, size - 1), random.Next(1, size - 1)] = 100;
        }

        return new HeatDiffusion(heat, edge);
    }

    /// <summary>Lets the heat spread.</summary>
    /// <param name="steps">How many steps, 0 to <see cref="MostSteps" />.</param>
    /// <exception cref="ArgumentOutOfRangeException">The steps are out of range.</exception>
    public void Run(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        var next = new double[Size, Size];
        for (var step = 0; step < steps; step++)
        {
            for (var row = 0; row < Size; row++)
            {
                for (var column = 0; column < Size; column++)
                {
                    var here = heat[row, column];
                    next[row, column] = here + Rate * (Neighbour(row - 1, column, here) + Neighbour(row + 1, column, here) + Neighbour(row, column - 1, here) + Neighbour(row, column + 1, here) - 4 * here);
                }
            }

            Array.Copy(next, heat, heat.Length);
        }
    }

    /// <summary>Draws the plate, hotter cells darker, scaled to its hottest cell right now so the shape stays visible as the heat fades.</summary>
    /// <returns>One line per row, each cell drawn twice as wide so the plate looks square.</returns>
    public IReadOnlyList<string> Render()
    {
        var hottest = Math.Max(Peak, 1e-300);
        return [.. Enumerable.Range(0, Size).Select(row => string.Concat(Enumerable.Range(0, Size).Select(column =>
        {
            var level = (int)Math.Round(Math.Max(0, heat[row, column]) / hottest * (Shades.Length - 1));
            return new string(Shades[Math.Min(Shades.Length - 1, level)], 2);
        })).TrimEnd())];
    }

    private double Neighbour(int row, int column, double here)
    {
        if (row >= 0 && row < Size && column >= 0 && column < Size)
        {
            return heat[row, column];
        }

        return edge == PlateEdge.Insulated ? here : 0;
    }
}
