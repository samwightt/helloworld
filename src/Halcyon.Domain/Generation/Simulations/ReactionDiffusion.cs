namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The Gray-Scott reaction-diffusion model: a chemical U is fed in at rate F, a second chemical V is made from U (U + 2V → 3V) and removed at rate F + k. Both diffuse, V more slowly than U, and for suitable F and k the mixture self-organises into spots, stripes or coral-like patterns, as Turing proposed for animal markings.</summary>
internal sealed class ReactionDiffusion
{
    /// <summary>The smallest side of the field.</summary>
    public const int LeastSide = 12;

    /// <summary>The largest side of the field.</summary>
    public const int MostSide = 200;

    /// <summary>The most steps in one run.</summary>
    public const int MostSteps = 100_000;

    private const string Shades = " .:-=+*#%@";
    private const double DiffusionU = 0.16;
    private const double DiffusionV = 0.08;

    private readonly double[,] u;
    private readonly double[,] v;
    private readonly double feed;
    private readonly double kill;

    private ReactionDiffusion(double[,] u, double[,] v, double feed, double kill)
    {
        this.u = u;
        this.v = v;
        this.feed = feed;
        this.kill = kill;
    }

    /// <summary>Gets the field's width.</summary>
    public int Width => v.GetLength(1);

    /// <summary>Gets the field's height.</summary>
    public int Height => v.GetLength(0);

    /// <summary>Gets the average concentration of V.</summary>
    public double MeanV => v.Cast<double>().Average();

    /// <summary>Gets the highest concentration of V anywhere.</summary>
    public double PeakV => v.Cast<double>().Max();

    /// <summary>Gets the share of cells where V is above 0.1, which measures how much of the field the pattern covers.</summary>
    public double Coverage => (double)v.Cast<double>().Count(value => value > 0.1) / v.Length;

    /// <summary>Gets the concentration of V in a cell.</summary>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <returns>The concentration, 0 to 1.</returns>
    public double V(int row, int column) => v[row, column];

    /// <summary>Starts with U everywhere and a small patch of V in the middle, jittered a little so the pattern can break symmetry.</summary>
    /// <param name="width">The field width, <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="height">The field height.</param>
    /// <param name="feed">The feed rate F, from 0 to 0.1.</param>
    /// <param name="kill">The kill rate k, from 0 to 0.1.</param>
    /// <param name="random">The source of the jitter.</param>
    /// <returns>The field at time zero.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static ReactionDiffusion Seed(int width, int height, double feed, double kill, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        ArgumentOutOfRangeException.ThrowIfNegative(feed);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(feed, 0.1);
        ArgumentOutOfRangeException.ThrowIfNegative(kill);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(kill, 0.1);
        var u = new double[height, width];
        var v = new double[height, width];
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                u[row, column] = 1;
            }
        }

        for (var row = height / 2 - 3; row <= height / 2 + 3; row++)
        {
            for (var column = width / 2 - 3; column <= width / 2 + 3; column++)
            {
                u[row, column] = 0.5 + 0.02 * random.NextDouble();
                v[row, column] = 0.25 + 0.02 * random.NextDouble();
            }
        }

        return new ReactionDiffusion(u, v, feed, kill);
    }

    /// <summary>Advances the chemistry on the wrapping field.</summary>
    /// <param name="steps">How many unit time steps, 0 to <see cref="MostSteps" />.</param>
    /// <exception cref="ArgumentOutOfRangeException">The steps are out of range.</exception>
    public void Run(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        var nextU = new double[Height, Width];
        var nextV = new double[Height, Width];
        for (var step = 0; step < steps; step++)
        {
            for (var row = 0; row < Height; row++)
            {
                int up = (row + Height - 1) % Height, down = (row + 1) % Height;
                for (var column = 0; column < Width; column++)
                {
                    int left = (column + Width - 1) % Width, right = (column + 1) % Width;
                    double a = u[row, column], b = v[row, column];
                    var laplaceU = u[up, column] + u[down, column] + u[row, left] + u[row, right] - 4 * a;
                    var laplaceV = v[up, column] + v[down, column] + v[row, left] + v[row, right] - 4 * b;
                    var reaction = a * b * b;
                    nextU[row, column] = Math.Clamp(a + DiffusionU * laplaceU - reaction + feed * (1 - a), 0, 1);
                    nextV[row, column] = Math.Clamp(b + DiffusionV * laplaceV + reaction - (feed + kill) * b, 0, 1);
                }
            }

            Array.Copy(nextU, u, u.Length);
            Array.Copy(nextV, v, v.Length);
        }
    }

    /// <summary>Draws the concentration of V, higher darker.</summary>
    /// <returns>One line per row.</returns>
    public IReadOnlyList<string> Render()
    {
        var top = Math.Max(PeakV, 1e-9);
        return [.. Enumerable.Range(0, Height).Select(row => new string([.. Enumerable.Range(0, Width).Select(column => Shades[Math.Min(Shades.Length - 1, (int)Math.Round(v[row, column] / top * (Shades.Length - 1)))])]).TrimEnd())];
    }
}
