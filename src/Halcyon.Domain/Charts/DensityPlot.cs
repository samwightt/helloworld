namespace Halcyon.Domain.Charts;

/// <summary>Draws a grid of visit counts as text, denser cells darker: the shared renderer behind the chaos game, the Lorenz attractor and the bifurcation diagram.</summary>
internal static class DensityPlot
{
    private const string Shades = " .:+*#@";

    /// <summary>Draws the counts.</summary>
    /// <param name="visits">How many times each cell was visited, by row then column.</param>
    /// <returns>One line per row, trailing spaces trimmed; unvisited cells are spaces and busier ones use <c>.:+*#@</c> by their share of the busiest cell.</returns>
    public static IReadOnlyList<string> Render(int[,] visits)
    {
        var busiest = Math.Max(1, visits.Cast<int>().Max());
        var lines = new List<string>();
        for (var y = 0; y < visits.GetLength(0); y++)
        {
            var line = new char[visits.GetLength(1)];
            for (var x = 0; x < line.Length; x++)
            {
                var count = visits[y, x];
                line[x] = count == 0 ? ' ' : Shades[1 + Math.Min(Shades.Length - 2, (count - 1) * (Shades.Length - 1) / busiest)];
            }

            lines.Add(new string(line).TrimEnd());
        }

        return lines;
    }
}
