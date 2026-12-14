namespace Halcyon.Domain.Generation.Simulations;

/// <summary>
/// Draws the Mandelbrot set, or a zoomed part of it, in text: each character is a point of the complex plane, shaded by how quickly the
/// point escapes to infinity under <c>z = z*z + c</c> (points that never escape are the darkest).
/// </summary>
internal static class Mandelbrot
{
    /// <summary>The fewest and most characters across or down.</summary>
    public const int LeastSize = 4, MostSize = 300;

    /// <summary>The fewest and most iterations to try before deciding a point never escapes.</summary>
    public const int LeastIterations = 1, MostIterations = 10_000;

    /// <summary>The shades from the fastest escape to a point that stays (the set itself).</summary>
    public const string Shades = " .:-=+*#%@";

    private const double ViewWidth = 3.5;

    // Terminal characters are about twice as tall as they are wide.
    private const double CharacterAspect = 0.5;

    /// <summary>
    /// Draws a view.
    /// </summary>
    /// <param name="width">Characters across, from <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="height">Characters down, from <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="centerReal">The real part of the point at the middle of the picture.</param>
    /// <param name="centerImaginary">The imaginary part of the point at the middle of the picture.</param>
    /// <param name="zoom">How much to magnify: 1 shows the whole set (3.5 units across), 2 shows half as much, and so on; positive.</param>
    /// <param name="iterations">How long to test each point, from <see cref="LeastIterations" /> to <see cref="MostIterations" />.</param>
    /// <returns>One line per row, without trailing spaces.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range, or a number is not finite.</exception>
    public static string Render(int width, int height, double centerReal, double centerImaginary, double zoom, int iterations)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(iterations, LeastIterations);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(iterations, MostIterations);
        if (!double.IsFinite(centerReal))
        {
            throw new ArgumentOutOfRangeException(nameof(centerReal), centerReal, "The center must be a finite number.");
        }

        if (!double.IsFinite(centerImaginary))
        {
            throw new ArgumentOutOfRangeException(nameof(centerImaginary), centerImaginary, "The center must be a finite number.");
        }

        if (!double.IsFinite(zoom) || zoom <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(zoom), zoom, "The zoom must be a positive, finite number.");
        }

        var step = ViewWidth / zoom / width;
        var lines = new List<string>();
        for (var row = 0; row < height; row++)
        {
            var imaginary = centerImaginary + ((row - ((height - 1) / 2.0)) * step / CharacterAspect);
            var line = new char[width];
            for (var column = 0; column < width; column++)
            {
                var real = centerReal + ((column - ((width - 1) / 2.0)) * step);
                line[column] = Shade(real, imaginary, iterations);
            }

            lines.Add(new string(line).TrimEnd());
        }

        return string.Join('\n', lines);
    }

    private static char Shade(double cr, double ci, int iterations)
    {
        double zr = 0, zi = 0;
        for (var i = 0; i < iterations; i++)
        {
            var next = (zr * zr) - (zi * zi) + cr;
            zi = (2 * zr * zi) + ci;
            zr = next;
            if ((zr * zr) + (zi * zi) > 4)
            {
                return Shades[Math.Min((int)(Math.Sqrt((double)i / iterations) * (Shades.Length - 1)), Shades.Length - 2)];
            }
        }

        return Shades[^1];
    }
}
