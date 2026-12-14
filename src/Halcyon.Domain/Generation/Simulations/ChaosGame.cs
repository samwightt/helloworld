namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The chaos game: a point repeatedly jumps part of the way towards a randomly chosen corner of a regular polygon, and the places it visits form a fractal (a Sierpinski triangle for three corners and a half-way jump).</summary>
internal sealed class ChaosGame
{
    /// <summary>The fewest corners.</summary>
    public const int LeastSides = 3;

    /// <summary>The most corners.</summary>
    public const int MostSides = 8;

    /// <summary>The smallest jump, as a percentage of the way to the corner.</summary>
    public const int LeastRatio = 10;

    /// <summary>The largest jump, as a percentage of the way to the corner.</summary>
    public const int MostRatio = 90;

    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSide = 8;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSide = 200;

    /// <summary>The most points that may be plotted.</summary>
    public const int MostPoints = 5_000_000;

    private const string Shades = " .:+*#@";

    private ChaosGame(int[,] visits) => Visits = visits;

    /// <summary>Gets how many times the point landed in each cell, by row then column.</summary>
    public int[,] Visits { get; }

    /// <summary>Plays the game.</summary>
    /// <param name="sides">The polygon's corners, <see cref="LeastSides" /> to <see cref="MostSides" />.</param>
    /// <param name="ratioPercent">How far the point jumps towards the chosen corner (10 to 90 per cent; 50 is half-way).</param>
    /// <param name="points">How many points to plot (after a short warm-up).</param>
    /// <param name="width">The grid width.</param>
    /// <param name="height">The grid height.</param>
    /// <param name="noRepeat">Forbid choosing the same corner twice in a row, which gives different fractals for four or more corners.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The visit counts.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static ChaosGame Play(int sides, int ratioPercent, int points, int width, int height, bool noRepeat, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, LeastSides);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sides, MostSides);
        ArgumentOutOfRangeException.ThrowIfLessThan(ratioPercent, LeastRatio);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(ratioPercent, MostRatio);
        ArgumentOutOfRangeException.ThrowIfNegative(points);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(points, MostPoints);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        double centreX = (width - 1) / 2.0, centreY = (height - 1) / 2.0;
        var corners = Enumerable.Range(0, sides).Select(corner =>
        {
            var angle = -Math.PI / 2 + 2 * Math.PI * corner / sides;
            return (X: centreX + centreX * Math.Cos(angle), Y: centreY + centreY * Math.Sin(angle));
        }).ToArray();
        var ratio = ratioPercent / 100.0;
        var visits = new int[height, width];
        var (x, y) = (centreX, centreY);
        var previous = -1;
        for (var step = -20; step < points; step++)
        {
            var corner = random.Next(sides);
            while (noRepeat && corner == previous)
            {
                corner = random.Next(sides);
            }

            previous = corner;
            x += (corners[corner].X - x) * ratio;
            y += (corners[corner].Y - y) * ratio;
            if (step >= 0)
            {
                visits[(int)Math.Round(y), (int)Math.Round(x)]++;
            }
        }

        return new ChaosGame(visits);
    }

    /// <summary>Draws the fractal, denser cells darker.</summary>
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
