using System.Globalization;

namespace Halcyon.Domain.Charts;

/// <summary>
/// Reads chart data from text: one point per line, either a bare number or <c>label number</c> (the number is the last word,
/// the label everything before it). Without a label a point is labelled with its 1-based position.
/// </summary>
internal static class DataPoints
{
    /// <summary>The most points a chart may have.</summary>
    public const int MostPoints = 1000;

    /// <summary>
    /// Parses chart data.
    /// </summary>
    /// <param name="text">The data; blank lines are skipped.</param>
    /// <returns>The points in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">There is no data, too much, or a line does not end in a non-negative finite number; the message names the line.</exception>
    public static IReadOnlyList<DataPoint> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var points = new List<DataPoint>();
        var lines = text.Split('\n');
        for (var number = 1; number <= lines.Length; number++)
        {
            var line = lines[number - 1].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var split = line.LastIndexOfAny([' ', '\t']);
            var last = split < 0 ? line : line[(split + 1)..];
            if (!double.TryParse(last, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
            {
                throw new FormatException($"Line {number}: '{last}' is not a number.");
            }

            if (value < 0)
            {
                throw new FormatException($"Line {number}: {last} is negative; charts need values of zero or more.");
            }

            var label = split < 0 ? (points.Count + 1).ToString(CultureInfo.InvariantCulture) : line[..split].Trim();
            points.Add(new DataPoint(label, value));
            if (points.Count > MostPoints)
            {
                throw new FormatException($"Line {number}: charts hold at most {MostPoints} points.");
            }
        }

        return points.Count == 0 ? throw new FormatException("There is no data to chart.") : points;
    }
}
