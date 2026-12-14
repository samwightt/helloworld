using System.Globalization;

namespace Halcyon.Domain.Charts;

/// <summary>
/// Draws numbers as text: horizontal bars with labels and values, or a one-line sparkline.
/// </summary>
internal static class TextChart
{
    /// <summary>The fewest and most columns a bar may span.</summary>
    public const int LeastWidth = 1, MostWidth = 200;

    private const string Blocks = "▁▂▃▄▅▆▇█";

    /// <summary>
    /// Draws horizontal bars, the largest value spanning <paramref name="width" /> columns.
    /// </summary>
    /// <param name="points">What to draw.</param>
    /// <param name="width">The columns the longest bar spans, from <see cref="LeastWidth" /> to <see cref="MostWidth" />.</param>
    /// <param name="fill">The character a bar is built from.</param>
    /// <returns>One line per point: <c>label | bar value</c>, labels padded to line up; a non-zero value always shows at least one column.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width" /> is out of range.</exception>
    /// <exception cref="ArgumentException"><paramref name="points" /> is empty.</exception>
    public static string Bars(IReadOnlyList<DataPoint> points, int width, char fill)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastWidth);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostWidth);
        var largest = Largest(points);
        var labelWidth = points.Max(point => point.Label.Length);
        var lines = points.Select(point =>
        {
            var columns = largest == 0 ? 0 : (int)Math.Round(point.Value / largest * width, MidpointRounding.AwayFromZero);
            if (point.Value > 0 && columns == 0)
            {
                columns = 1;
            }

            return $"{point.Label.PadRight(labelWidth)} | {new string(fill, columns)} {point.Value.ToString("0.##", CultureInfo.InvariantCulture)}";
        });
        return string.Join('\n', lines.Select(line => line.TrimEnd()));
    }

    /// <summary>
    /// Draws the values as a line of block characters, each as tall as its value is large next to the biggest.
    /// </summary>
    /// <param name="points">What to draw.</param>
    /// <returns>One character per point; the smallest block for zero or when every value is zero.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="points" /> is empty.</exception>
    public static string Sparkline(IReadOnlyList<DataPoint> points)
    {
        var largest = Largest(points);
        return string.Concat(points.Select(point => Blocks[largest == 0 ? 0 : (int)Math.Round(point.Value / largest * (Blocks.Length - 1), MidpointRounding.AwayFromZero)]));
    }

    private static double Largest(IReadOnlyList<DataPoint> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        return points.Count == 0 ? throw new ArgumentException("There is nothing to chart.", nameof(points)) : points.Max(point => point.Value);
    }
}
