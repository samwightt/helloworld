using System.Globalization;

namespace Halcyon.Domain.Charts;

/// <summary>A scatter plot of points on a character grid, optionally with a curve drawn through them.</summary>
internal static class ScatterPlot
{
    /// <summary>The mark for a data point.</summary>
    public const char PointMark = 'o';

    /// <summary>The mark for the curve.</summary>
    public const char CurveMark = '*';

    /// <summary>Draws the plot; the ranges fit the points and the curve over them, and points are drawn over the curve.</summary>
    /// <param name="points">The points.</param>
    /// <param name="curve">A function to draw across the x range of the points, or <see langword="null" />.</param>
    /// <param name="width">The columns (at least 10).</param>
    /// <param name="height">The rows (at least 10).</param>
    /// <returns>The grid lines (axes where zero is in range) and a footer line giving the ranges.</returns>
    /// <exception cref="ArgumentException">There are no points.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A side is smaller than 10 or larger than 200.</exception>
    public static IReadOnlyList<string> Render(IReadOnlyList<(double X, double Y)> points, Func<double, double>? curve, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, FunctionPlot.LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, FunctionPlot.MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, FunctionPlot.LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, FunctionPlot.MostSide);
        if (points.Count == 0)
        {
            throw new ArgumentException("There are no points to plot.", nameof(points));
        }

        var (left, right) = Pad(points.Min(point => point.X), points.Max(point => point.X));
        var curveValues = curve is null ? [] : Enumerable.Range(0, width).Select(column => curve(left + (right - left) * column / (width - 1))).ToArray();
        var ys = points.Select(point => point.Y).Concat(curveValues.Where(double.IsFinite)).ToList();
        var (bottom, top) = Pad(ys.Min(), ys.Max());
        var canvas = new PlotCanvas(width, height, left, right, bottom, top);
        canvas.DrawAxes();
        for (var column = 0; column < curveValues.Length; column++)
        {
            if (double.IsFinite(curveValues[column]))
            {
                canvas.PutInColumn(column, curveValues[column], CurveMark);
            }
        }

        foreach (var (x, y) in points)
        {
            canvas.Put(x, y, PointMark);
        }

        var lines = canvas.Lines().ToList();
        lines.Add(string.Create(CultureInfo.InvariantCulture, $"x from {left:0.###} to {right:0.###}, y from {bottom:0.###} to {top:0.###}  ({PointMark} data{(curve is null ? string.Empty : $", {CurveMark} fit")})"));
        return lines;
    }

    private static (double Low, double High) Pad(double low, double high) => low < high ? (low, high) : (low - 1, high + 1);
}
