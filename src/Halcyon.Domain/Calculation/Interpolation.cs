namespace Halcyon.Domain.Calculation;

/// <summary>How values between known points are estimated.</summary>
internal enum InterpolationMethod
{
    /// <summary>Straight lines between neighbouring points.</summary>
    Linear,

    /// <summary>The single polynomial through every point; exact but wild with many points.</summary>
    Lagrange,

    /// <summary>A natural cubic spline: smooth joined cubics with no bending at the ends.</summary>
    Spline,

    /// <summary>The value of the closest known point.</summary>
    Nearest,
}

/// <summary>A function through a set of known points, evaluated anywhere between the first and the last.</summary>
internal sealed class Interpolation
{
    /// <summary>The fewest points.</summary>
    public const int LeastPoints = 2;

    /// <summary>The most points (a Lagrange polynomial through more is numerically useless).</summary>
    public const int MostPoints = 500;

    /// <summary>The most points a Lagrange polynomial is allowed through.</summary>
    public const int MostLagrangePoints = 25;

    private readonly double[] xs;
    private readonly double[] ys;
    private readonly double[] curvature;
    private readonly InterpolationMethod method;

    private Interpolation(double[] xs, double[] ys, InterpolationMethod method)
    {
        this.xs = xs;
        this.ys = ys;
        this.method = method;
        curvature = method == InterpolationMethod.Spline ? SecondDerivatives(xs, ys) : [];
    }

    /// <summary>Gets the smallest x of the known points.</summary>
    public double Low => xs[0];

    /// <summary>Gets the largest x of the known points.</summary>
    public double High => xs[^1];

    /// <summary>Builds an interpolation through points.</summary>
    /// <param name="points">The known (x, y) points in any order, at least <see cref="LeastPoints" />, with distinct x values.</param>
    /// <param name="method">How to estimate between them.</param>
    /// <returns>The interpolation.</returns>
    /// <exception cref="ArgumentException">There are too few or too many points, two share an x, or too many for Lagrange.</exception>
    public static Interpolation Through(IReadOnlyList<(double X, double Y)> points, InterpolationMethod method)
    {
        if (points.Count is < LeastPoints or > MostPoints)
        {
            throw new ArgumentException($"Give {LeastPoints} to {MostPoints} points, not {points.Count}.");
        }

        if (method == InterpolationMethod.Lagrange && points.Count > MostLagrangePoints)
        {
            throw new ArgumentException($"A Lagrange polynomial is limited to {MostLagrangePoints} points; use the spline for more.");
        }

        var sorted = points.OrderBy(p => p.X).ToArray();
        for (var i = 1; i < sorted.Length; i++)
        {
            if (sorted[i].X == sorted[i - 1].X)
            {
                throw new ArgumentException($"Two points share x = {sorted[i].X}; each x may appear once.");
            }
        }

        return new Interpolation([.. sorted.Select(p => p.X)], [.. sorted.Select(p => p.Y)], method);
    }

    /// <summary>Estimates y at an x.</summary>
    /// <param name="x">An x from <see cref="Low" /> to <see cref="High" />.</param>
    /// <returns>The estimate.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="x" /> lies outside the known points; extrapolation is not offered because every method guesses wildly there.</exception>
    public double At(double x)
    {
        if (!(x >= Low && x <= High))
        {
            throw new ArgumentOutOfRangeException(nameof(x), $"{x} is outside the known points ({Low} to {High}).");
        }

        return method switch
        {
            InterpolationMethod.Lagrange => Lagrange(x),
            InterpolationMethod.Nearest => Nearest(x),
            _ => Piece(x),
        };
    }

    private static double[] SecondDerivatives(double[] xs, double[] ys)
    {
        var n = xs.Length;
        var m = new double[n];
        var u = new double[n];
        for (var i = 1; i < n - 1; i++)
        {
            var sigma = (xs[i] - xs[i - 1]) / (xs[i + 1] - xs[i - 1]);
            var p = (sigma * m[i - 1]) + 2;
            m[i] = (sigma - 1) / p;
            var slope = ((ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i])) - ((ys[i] - ys[i - 1]) / (xs[i] - xs[i - 1]));
            u[i] = ((6 * slope / (xs[i + 1] - xs[i - 1])) - (sigma * u[i - 1])) / p;
        }

        for (var k = n - 2; k >= 0; k--)
        {
            m[k] = (m[k] * m[k + 1]) + u[k];
        }

        return m;
    }

    private int Interval(double x)
    {
        var index = Array.BinarySearch(xs, x);
        return index >= 0 ? Math.Min(index, xs.Length - 2) : Math.Clamp(~index - 1, 0, xs.Length - 2);
    }

    private double Piece(double x)
    {
        var i = Interval(x);
        var h = xs[i + 1] - xs[i];
        if (method == InterpolationMethod.Linear)
        {
            return ys[i] + ((ys[i + 1] - ys[i]) * (x - xs[i]) / h);
        }

        var a = (xs[i + 1] - x) / h;
        var b = (x - xs[i]) / h;
        return (a * ys[i]) + (b * ys[i + 1]) + (((((a * a * a) - a) * curvature[i]) + (((b * b * b) - b) * curvature[i + 1])) * h * h / 6);
    }

    private double Nearest(double x)
    {
        var i = Interval(x);
        return x - xs[i] < xs[i + 1] - x ? ys[i] : ys[i + 1];
    }

    private double Lagrange(double x)
    {
        var total = 0.0;
        for (var i = 0; i < xs.Length; i++)
        {
            var term = ys[i];
            for (var j = 0; j < xs.Length; j++)
            {
                if (j != i)
                {
                    term *= (x - xs[j]) / (xs[i] - xs[j]);
                }
            }

            total += term;
        }

        return total;
    }
}
