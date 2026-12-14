using System.Globalization;

namespace Halcyon.Domain.Charts;

/// <summary>A Bézier curve of any degree, defined by control points and evaluated with de Casteljau's algorithm.</summary>
internal sealed class BezierCurve
{
    /// <summary>The fewest control points (a straight line).</summary>
    public const int LeastPoints = 2;

    /// <summary>The most control points.</summary>
    public const int MostPoints = 20;

    /// <summary>The smallest side of the drawing.</summary>
    public const int LeastSide = 10;

    /// <summary>The largest side of the drawing.</summary>
    public const int MostSide = 200;

    private BezierCurve(IReadOnlyList<(double X, double Y)> controls) => Controls = controls;

    /// <summary>Gets the control points.</summary>
    public IReadOnlyList<(double X, double Y)> Controls { get; }

    /// <summary>Gets the degree: one less than the number of control points (2 is quadratic, 3 is cubic).</summary>
    public int Degree => Controls.Count - 1;

    /// <summary>Creates a curve.</summary>
    /// <param name="controls">The control points, <see cref="LeastPoints" /> to <see cref="MostPoints" /> of them.</param>
    /// <returns>The curve.</returns>
    /// <exception cref="ArgumentException">There are too few or too many points, or a coordinate is not finite.</exception>
    public static BezierCurve Of(IReadOnlyList<(double X, double Y)> controls)
    {
        if (controls.Count is < LeastPoints or > MostPoints)
        {
            throw new ArgumentException($"A Bézier curve needs {LeastPoints} to {MostPoints} control points, not {controls.Count}.");
        }

        if (controls.Any(point => !double.IsFinite(point.X) || !double.IsFinite(point.Y)))
        {
            throw new ArgumentException("The control points must be finite numbers.");
        }

        return new BezierCurve([.. controls]);
    }

    /// <summary>Parses control points written as <c>x,y</c>.</summary>
    /// <param name="text">The point, such as <c>3,4.5</c>.</param>
    /// <returns>The point.</returns>
    /// <exception cref="FormatException">The text is not two numbers separated by a comma.</exception>
    public static (double X, double Y) ParsePoint(string text)
    {
        var parts = text.Split(',');
        if (parts.Length != 2
            || !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
            || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
        {
            throw new FormatException($"'{text}' is not a point; write it as x,y such as 3,4.5.");
        }

        return (x, y);
    }

    /// <summary>Finds the point at a parameter by repeatedly interpolating between neighbouring control points.</summary>
    /// <param name="t">The parameter: 0 is the first control point and 1 the last.</param>
    /// <returns>The point.</returns>
    public (double X, double Y) At(double t)
    {
        var level = Controls.ToArray();
        for (var size = level.Length; size > 1; size--)
        {
            for (var i = 0; i < size - 1; i++)
            {
                level[i] = (level[i].X + (level[i + 1].X - level[i].X) * t, level[i].Y + (level[i + 1].Y - level[i].Y) * t);
            }
        }

        return level[0];
    }

    /// <summary>Samples the curve at evenly spaced parameters.</summary>
    /// <param name="count">How many points, at least 2.</param>
    /// <returns>The points, from the first control point to the last.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is below 2.</exception>
    public IReadOnlyList<(double X, double Y)> Sample(int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 2);
        return [.. Enumerable.Range(0, count).Select(i => At(i / (count - 1.0)))];
    }

    /// <summary>Estimates the curve's length by summing the segments between many samples.</summary>
    /// <returns>The approximate arc length.</returns>
    public double Length()
    {
        var points = Sample(2001);
        return Enumerable.Range(1, points.Count - 1).Sum(i => Math.Sqrt(Math.Pow(points[i].X - points[i - 1].X, 2) + Math.Pow(points[i].Y - points[i - 1].Y, 2)));
    }

    /// <summary>Draws the curve (<c>*</c>), its control polygon (<c>.</c>) and the control points (<c>O</c>).</summary>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <returns>The picture, one line per row.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range.</exception>
    public IReadOnlyList<string> Render(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        double minX = Controls.Min(p => p.X), maxX = Controls.Max(p => p.X), minY = Controls.Min(p => p.Y), maxY = Controls.Max(p => p.Y);
        var spanX = maxX - minX > 1e-12 ? maxX - minX : 1;
        var spanY = maxY - minY > 1e-12 ? maxY - minY : 1;
        var canvas = new PlotCanvas(width, height, minX, minX + spanX, minY, minY + spanY);
        for (var i = 1; i < Controls.Count; i++)
        {
            for (var step = 0; step <= 200; step++)
            {
                var t = step / 200.0;
                canvas.Put(Controls[i - 1].X + (Controls[i].X - Controls[i - 1].X) * t, Controls[i - 1].Y + (Controls[i].Y - Controls[i - 1].Y) * t, '.');
            }
        }

        foreach (var (x, y) in Sample(width * 4))
        {
            canvas.Put(x, y, '*');
        }

        foreach (var (x, y) in Controls)
        {
            canvas.Put(x, y, 'O');
        }

        return canvas.Lines();
    }
}
