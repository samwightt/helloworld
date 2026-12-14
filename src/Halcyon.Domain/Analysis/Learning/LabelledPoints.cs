using System.Globalization;

namespace Halcyon.Domain.Analysis.Learning;

/// <summary>A point on the plane with the label of the group it belongs to.</summary>
/// <param name="X">Its x coordinate.</param>
/// <param name="Y">Its y coordinate.</param>
/// <param name="Label">Its group.</param>
internal sealed record LabelledPoint(double X, double Y, string Label);

/// <summary>Reads the <c>x y label</c> training format shared by the models that learn from labelled points on a plane.</summary>
internal static class LabelledPoints
{
    /// <summary>Reads labelled points.</summary>
    /// <param name="text">One point per line as <c>x y label</c>; spaces, tabs, commas and semicolons separate the fields; blank lines are skipped and <c>#</c> starts a comment.</param>
    /// <returns>The points in order, possibly none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">A line is not <c>x y label</c> with finite numbers.</exception>
    public static IReadOnlyList<LabelledPoint> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var points = new List<LabelledPoint>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var words = raw.Split('#')[0].Split([' ', '\t', ',', ';', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            if (words.Length != 3
                || !double.TryParse(words[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
                || !double.TryParse(words[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
                || !double.IsFinite(x) || !double.IsFinite(y))
            {
                throw new FormatException($"Line {number}: expected 'x y label'.");
            }

            points.Add(new LabelledPoint(x, y, words[2]));
        }

        return points;
    }
}
