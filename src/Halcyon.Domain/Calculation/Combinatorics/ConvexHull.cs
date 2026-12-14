using System.Globalization;
using System.Text;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>The convex hull of points with whole-number coordinates (Andrew's monotone chain), with its area and perimeter, and a text plot.</summary>
internal static class ConvexHull
{
    /// <summary>The largest absolute coordinate accepted.</summary>
    public const int MostCoordinate = 1_000_000;

    /// <summary>The most points accepted.</summary>
    public const int MostPoints = 10_000;

    /// <summary>The widest plot drawn, in columns.</summary>
    public const int MostPlotWidth = 78;

    /// <summary>The tallest plot drawn, in rows.</summary>
    public const int MostPlotHeight = 30;

    /// <summary>A point on the grid.</summary>
    /// <param name="X">The horizontal coordinate.</param>
    /// <param name="Y">The vertical coordinate, growing upwards.</param>
    public readonly record struct Point(int X, int Y);

    /// <summary>Parses a point written <c>x:y</c>.</summary>
    /// <param name="text">The text, such as <c>3:-4</c>.</param>
    /// <returns>The point.</returns>
    /// <exception cref="FormatException">The text is not two whole numbers within the coordinate limit.</exception>
    public static Point Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parts = text.Split(':');
        if (parts.Length != 2
            || !int.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var x) || Math.Abs(x) > MostCoordinate
            || !int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var y) || Math.Abs(y) > MostCoordinate)
        {
            throw new FormatException($"'{text}' is not a point; write it as x:y with whole numbers up to {MostCoordinate} either way.");
        }

        return new Point(x, y);
    }

    /// <summary>Finds the corners of the smallest convex polygon holding all the points.</summary>
    /// <param name="points">1 to <see cref="MostPoints" /> points; duplicates are fine.</param>
    /// <returns>The corners counter-clockwise from the lowest-leftmost one, without collinear points on the edges; a single point or a line gives one or two corners.</returns>
    /// <exception cref="ArgumentException">There are no points or too many.</exception>
    public static IReadOnlyList<Point> Hull(IReadOnlyList<Point> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (points.Count is 0 or > MostPoints)
        {
            throw new ArgumentException($"Give 1 to {MostPoints} points.", nameof(points));
        }

        var sorted = points.Distinct().OrderBy(point => point.X).ThenBy(point => point.Y).ToList();
        if (sorted.Count < 3)
        {
            return sorted;
        }

        return Finish(sorted);
    }

    /// <summary>Gets the area of a polygon given its corners in order.</summary>
    /// <param name="corners">The corners.</param>
    /// <returns>The area; zero for fewer than three corners.</returns>
    public static double Area(IReadOnlyList<Point> corners)
    {
        long twice = 0;
        for (var index = 0; index < corners.Count; index++)
        {
            var (a, b) = (corners[index], corners[(index + 1) % corners.Count]);
            twice += ((long)a.X * b.Y) - ((long)b.X * a.Y);
        }

        return Math.Abs(twice) / 2.0;
    }

    /// <summary>Gets the perimeter of a polygon given its corners in order; a two-corner "polygon" counts its segment twice.</summary>
    /// <param name="corners">The corners.</param>
    /// <returns>The length around.</returns>
    public static double Perimeter(IReadOnlyList<Point> corners) =>
        corners.Count < 2 ? 0 : Enumerable.Range(0, corners.Count).Sum(index => Distance(corners[index], corners[(index + 1) % corners.Count]));

    /// <summary>Draws the points on a grid: <c>H</c> for hull corners, <c>*</c> for other points.</summary>
    /// <param name="points">The points.</param>
    /// <param name="corners">The hull corners.</param>
    /// <returns>One line per row, top row first.</returns>
    /// <exception cref="ArgumentException">The points span more than <see cref="MostPlotWidth" /> columns or <see cref="MostPlotHeight" /> rows.</exception>
    public static IReadOnlyList<string> Plot(IReadOnlyList<Point> points, IReadOnlyList<Point> corners)
    {
        int left = points.Min(point => point.X), right = points.Max(point => point.X), bottom = points.Min(point => point.Y), top = points.Max(point => point.Y);
        if (right - left + 1 > MostPlotWidth || top - bottom + 1 > MostPlotHeight)
        {
            throw new ArgumentException($"A plot fits at most {MostPlotWidth} columns by {MostPlotHeight} rows.");
        }

        var rows = new List<string>();
        for (var y = top; y >= bottom; y--)
        {
            var row = new StringBuilder();
            for (var x = left; x <= right; x++)
            {
                var here = new Point(x, y);
                row.Append(corners.Contains(here) ? 'H' : points.Contains(here) ? '*' : '.');
            }

            rows.Add(row.ToString());
        }

        return rows;
    }

    private static List<Point> Finish(List<Point> sorted)
    {
        var lower = Chain(sorted);
        var upper = Chain(Enumerable.Reverse(sorted));
        lower.RemoveAt(lower.Count - 1);
        upper.RemoveAt(upper.Count - 1);
        return [.. lower, .. upper];
    }

    private static List<Point> Chain(IEnumerable<Point> points)
    {
        var chain = new List<Point>();
        foreach (var point in points)
        {
            while (chain.Count >= 2 && Cross(chain[^2], chain[^1], point) <= 0)
            {
                chain.RemoveAt(chain.Count - 1);
            }

            chain.Add(point);
        }

        return chain;
    }

    private static long Cross(Point origin, Point a, Point b) => ((long)(a.X - origin.X) * (b.Y - origin.Y)) - ((long)(a.Y - origin.Y) * (b.X - origin.X));

    private static double Distance(Point a, Point b) => Math.Sqrt(Math.Pow((double)a.X - b.X, 2) + Math.Pow((double)a.Y - b.Y, 2));
}
