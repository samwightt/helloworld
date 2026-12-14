using System.Numerics;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The Newton fractal of <c>z^n - 1</c>: every point of the complex plane is coloured by which of the n roots of unity Newton's method converges to from there. The boundaries between the basins are fractal, and a relaxation factor other than 1 bends them into new shapes.</summary>
internal sealed class NewtonFractal
{
    /// <summary>The lowest degree.</summary>
    public const int LeastDegree = 2;

    /// <summary>The highest degree, so each root has its own glyph.</summary>
    public const int MostDegree = 8;

    /// <summary>The smallest side of the picture.</summary>
    public const int LeastSize = 4;

    /// <summary>The largest side of the picture.</summary>
    public const int MostSize = 300;

    /// <summary>The glyphs, one per root; a point that converges to none is blank.</summary>
    public const string Glyphs = "o+x*#@%&";

    private const int MaxIterations = 60;
    private const double Tolerance = 1e-6;

    private readonly int[,] basin;

    private NewtonFractal(int degree, int[,] basin)
    {
        Degree = degree;
        this.basin = basin;
    }

    /// <summary>Gets the degree n of the polynomial <c>z^n - 1</c>.</summary>
    public int Degree { get; }

    /// <summary>Gets the roots of <c>z^n - 1</c>, which are the n-th roots of unity.</summary>
    /// <param name="degree">The degree.</param>
    /// <returns>The roots, counter-clockwise from 1.</returns>
    public static IReadOnlyList<Complex> Roots(int degree) => [.. Enumerable.Range(0, degree).Select(k => Complex.FromPolarCoordinates(1, 2 * Math.PI * k / degree))];

    /// <summary>Runs Newton's method from every pixel.</summary>
    /// <param name="degree">The degree, from <see cref="LeastDegree" /> to <see cref="MostDegree" />.</param>
    /// <param name="width">The width in characters.</param>
    /// <param name="height">The height in characters.</param>
    /// <param name="relaxation">The step multiplier: 1 is Newton's method, other values give the "Nova" variants; it must be positive.</param>
    /// <param name="centreReal">The real part of the picture's centre.</param>
    /// <param name="centreImaginary">The imaginary part of the picture's centre.</param>
    /// <param name="zoom">The magnification, positive; 1 shows about four units across.</param>
    /// <returns>The fractal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static NewtonFractal Compute(int degree, int width, int height, double relaxation, double centreReal, double centreImaginary, double zoom)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, LeastDegree);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(degree, MostDegree);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(relaxation, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(zoom, 0);
        var roots = Roots(degree);
        var basin = new int[height, width];
        var span = 4 / zoom;
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var start = new Complex(
                    centreReal + (((column + 0.5) / width) - 0.5) * span,
                    centreImaginary - (((row + 0.5) / height) - 0.5) * span * height / width * 2);
                basin[row, column] = Converge(start, degree, relaxation, roots);
            }
        }

        return new NewtonFractal(degree, basin);
    }

    /// <summary>Works out what share of the picture converges to each root.</summary>
    /// <returns>One share per root, counter-clockwise from 1, each between 0 and 1.</returns>
    public double[] BasinShares()
    {
        var counts = new int[Degree];
        foreach (var root in basin)
        {
            if (root >= 0)
            {
                counts[root]++;
            }
        }

        return [.. counts.Select(count => (double)count / basin.Length)];
    }

    /// <summary>Draws the picture.</summary>
    /// <returns>One line per row, one glyph per root and a space where Newton's method did not settle.</returns>
    public IReadOnlyList<string> Render()
    {
        var lines = new List<string>();
        for (var row = 0; row < basin.GetLength(0); row++)
        {
            lines.Add(string.Concat(Enumerable.Range(0, basin.GetLength(1)).Select(column => basin[row, column] < 0 ? ' ' : Glyphs[basin[row, column]])).TrimEnd());
        }

        return lines;
    }

    private static int Converge(Complex z, int degree, double relaxation, IReadOnlyList<Complex> roots)
    {
        for (var i = 0; i < MaxIterations; i++)
        {
            if (z == Complex.Zero)
            {
                return -1;
            }

            var power = Complex.Pow(z, degree - 1);
            z -= relaxation * ((power * z) - 1) / (degree * power);
            if (double.IsNaN(z.Real) || double.IsInfinity(z.Real))
            {
                return -1;
            }

            for (var k = 0; k < roots.Count; k++)
            {
                if ((z - roots[k]).Magnitude < Tolerance)
                {
                    return k;
                }
            }
        }

        return -1;
    }
}
