using System.Globalization;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>Finds a short tour through named points on a plane: exactly for a dozen points or fewer, and by nearest neighbour with 2-opt improvement beyond that.</summary>
internal static class TravellingSalesman
{
    /// <summary>The most points that are solved exactly.</summary>
    public const int MostExact = 12;

    /// <summary>The most points accepted.</summary>
    public const int MostPoints = 200;

    /// <summary>A named place.</summary>
    /// <param name="Name">What to call it.</param>
    /// <param name="X">The horizontal coordinate.</param>
    /// <param name="Y">The vertical coordinate.</param>
    public readonly record struct Point(string Name, double X, double Y);

    /// <summary>A tour found by <see cref="Solve" />.</summary>
    /// <param name="Order">The points in visiting order, starting with the first point given.</param>
    /// <param name="Length">The total distance, including the way back to the start when the tour is closed.</param>
    /// <param name="Exact"><see langword="true" /> when the tour is provably the shortest.</param>
    public sealed record Tour(IReadOnlyList<Point> Order, double Length, bool Exact);

    /// <summary>Parses a point written <c>name:x:y</c>.</summary>
    /// <param name="text">The text, such as <c>paris:2.5:-1</c>.</param>
    /// <returns>The point.</returns>
    /// <exception cref="FormatException">The text is not a name and two finite numbers.</exception>
    public static Point Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parts = text.Split(':');
        if (parts.Length != 3 || parts[0].Length == 0
            || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) || !double.IsFinite(x)
            || !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var y) || !double.IsFinite(y))
        {
            throw new FormatException($"'{text}' is not a point; write it as name:x:y.");
        }

        return new Point(parts[0], x, y);
    }

    /// <summary>Finds a short tour that starts at the first point.</summary>
    /// <param name="points">1 to <see cref="MostPoints" /> points.</param>
    /// <param name="closed">Whether the tour returns to its start.</param>
    /// <returns>The tour.</returns>
    /// <exception cref="ArgumentException">There are no points or too many.</exception>
    public static Tour Solve(IReadOnlyList<Point> points, bool closed)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (points.Count is 0 or > MostPoints)
        {
            throw new ArgumentException($"Give 1 to {MostPoints} points.", nameof(points));
        }

        var order = points.Count <= MostExact ? Exact(points, closed) : Improve(points, Nearest(points), closed);
        return new Tour([.. order.Select(index => points[index])], Length(points, order, closed), points.Count <= MostExact);
    }

    private static double Distance(IReadOnlyList<Point> points, int a, int b) => Math.Sqrt(Math.Pow(points[a].X - points[b].X, 2) + Math.Pow(points[a].Y - points[b].Y, 2));

    private static double Length(IReadOnlyList<Point> points, List<int> order, bool closed) =>
        Enumerable.Range(0, order.Count - 1).Sum(step => Distance(points, order[step], order[step + 1])) + (closed && order.Count > 1 ? Distance(points, order[^1], order[0]) : 0);

    private static List<int> Nearest(IReadOnlyList<Point> points)
    {
        var order = new List<int> { 0 };
        var left = Enumerable.Range(1, points.Count - 1).ToList();
        while (left.Count > 0)
        {
            var next = left.MinBy(candidate => Distance(points, order[^1], candidate));
            order.Add(next);
            left.Remove(next);
        }

        return order;
    }

    private static List<int> Improve(IReadOnlyList<Point> points, List<int> order, bool closed)
    {
        for (var improved = true; improved;)
        {
            improved = false;
            for (var i = 1; i < order.Count - 1; i++)
            {
                for (var j = i + 1; j < order.Count; j++)
                {
                    var after = j + 1 < order.Count ? order[j + 1] : closed ? order[0] : -1;
                    var before = Distance(points, order[i - 1], order[i]) + (after >= 0 ? Distance(points, order[j], after) : 0);
                    var swapped = Distance(points, order[i - 1], order[j]) + (after >= 0 ? Distance(points, order[i], after) : 0);
                    if (swapped < before - 1e-9)
                    {
                        order.Reverse(i, j - i + 1);
                        improved = true;
                    }
                }
            }
        }

        return order;
    }

    private static List<int> Exact(IReadOnlyList<Point> points, bool closed)
    {
        var count = points.Count;
        if (count == 1)
        {
            return [0];
        }

        var size = 1 << count;
        var best = new double[size, count];
        var from = new int[size, count];
        for (var mask = 0; mask < size; mask++)
        {
            for (var last = 0; last < count; last++)
            {
                best[mask, last] = double.PositiveInfinity;
            }
        }

        best[1, 0] = 0;
        for (var mask = 1; mask < size; mask += 2)
        {
            for (var last = 0; last < count; last++)
            {
                if (double.IsInfinity(best[mask, last]))
                {
                    continue;
                }

                for (var next = 1; next < count; next++)
                {
                    var extended = mask | (1 << next);
                    var cost = best[mask, last] + Distance(points, last, next);
                    if (extended != mask && cost < best[extended, next])
                    {
                        best[extended, next] = cost;
                        from[extended, next] = last;
                    }
                }
            }
        }

        var full = size - 1;
        var end = Enumerable.Range(1, count - 1).MinBy(last => best[full, last] + (closed ? Distance(points, last, 0) : 0));
        var order = new List<int>();
        for (int mask = full, current = end; current != 0 || mask != 1;)
        {
            order.Add(current);
            (mask, current) = (mask ^ (1 << current), from[mask, current]);
        }

        order.Add(0);
        order.Reverse();
        return order;
    }
}
