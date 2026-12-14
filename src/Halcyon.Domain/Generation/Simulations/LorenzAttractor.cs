namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The planes of the three-dimensional Lorenz system that may be drawn.</summary>
internal enum LorenzPlane
{
    /// <summary>Looking along the y axis: the classic butterfly.</summary>
    XZ,

    /// <summary>Looking along the z axis.</summary>
    XY,

    /// <summary>Looking along the x axis.</summary>
    YZ,
}

/// <summary>The Lorenz system, a chaotic model of convection: dx/dt = σ(y − x), dy/dt = x(ρ − z) − y, dz/dt = xy − βz, integrated with fourth-order Runge-Kutta and drawn as a density plot of the trajectory.</summary>
internal sealed class LorenzAttractor
{
    /// <summary>The most integration steps.</summary>
    public const int MostSteps = 5_000_000;

    /// <summary>The smallest side of the grid.</summary>
    public const int LeastSide = 8;

    /// <summary>The largest side of the grid.</summary>
    public const int MostSide = 200;

    private const string Shades = " .:+*#@";
    private const int WarmUp = 500;

    private LorenzAttractor(IReadOnlyList<(double X, double Y, double Z)> path) => Path = path;

    /// <summary>Gets the trajectory after the warm-up, one point per step.</summary>
    public IReadOnlyList<(double X, double Y, double Z)> Path { get; }

    /// <summary>Integrates the system from (1, 1, 1).</summary>
    /// <param name="sigma">σ, the Prandtl number (classically 10).</param>
    /// <param name="rho">ρ, the Rayleigh number (classically 28; the system is chaotic above about 24.74).</param>
    /// <param name="beta">β, a geometry factor (classically 8/3).</param>
    /// <param name="steps">How many points to record after a short warm-up.</param>
    /// <param name="dt">The time step.</param>
    /// <returns>The trajectory.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The steps are out of range or <paramref name="dt" /> is not positive.</exception>
    /// <exception cref="ArgumentException">A parameter is not a finite number.</exception>
    /// <exception cref="InvalidOperationException">The trajectory diverged to infinity.</exception>
    public static LorenzAttractor Integrate(double sigma, double rho, double beta, int steps, double dt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dt);
        if (!double.IsFinite(sigma) || !double.IsFinite(rho) || !double.IsFinite(beta) || !double.IsFinite(dt))
        {
            throw new ArgumentException("The parameters must be finite numbers.");
        }

        (double X, double Y, double Z) Slope((double X, double Y, double Z) p) => (sigma * (p.Y - p.X), p.X * (rho - p.Z) - p.Y, p.X * p.Y - beta * p.Z);
        (double X, double Y, double Z) Nudge((double X, double Y, double Z) p, (double X, double Y, double Z) d, double h) => (p.X + d.X * h, p.Y + d.Y * h, p.Z + d.Z * h);
        var state = (X: 1.0, Y: 1.0, Z: 1.0);
        var path = new List<(double X, double Y, double Z)>(steps);
        for (var step = -WarmUp; step < steps; step++)
        {
            var k1 = Slope(state);
            var k2 = Slope(Nudge(state, k1, dt / 2));
            var k3 = Slope(Nudge(state, k2, dt / 2));
            var k4 = Slope(Nudge(state, k3, dt));
            state = (state.X + dt / 6 * (k1.X + 2 * k2.X + 2 * k3.X + k4.X), state.Y + dt / 6 * (k1.Y + 2 * k2.Y + 2 * k3.Y + k4.Y), state.Z + dt / 6 * (k1.Z + 2 * k2.Z + 2 * k3.Z + k4.Z));
            if (!double.IsFinite(state.X + state.Y + state.Z))
            {
                throw new InvalidOperationException("The trajectory diverged to infinity; try a smaller --dt.");
            }

            if (step >= 0)
            {
                path.Add(state);
            }
        }

        return new LorenzAttractor(path);
    }

    /// <summary>Draws the trajectory projected onto a plane, denser cells darker.</summary>
    /// <param name="plane">The plane to look at; the second axis points up.</param>
    /// <param name="width">The grid width.</param>
    /// <param name="height">The grid height.</param>
    /// <returns>One line per row; empty cells are spaces and visited ones use <c>.:+*#@</c> by their share of the busiest cell.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The grid is out of range.</exception>
    public IReadOnlyList<string> Render(LorenzPlane plane, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        if (Path.Count == 0)
        {
            return Enumerable.Repeat(string.Empty, height).ToArray();
        }

        var points = Path.Select(p => plane switch
        {
            LorenzPlane.XZ => (A: p.X, B: p.Z),
            LorenzPlane.XY => (A: p.X, B: p.Y),
            _ => (A: p.Y, B: p.Z),
        }).ToArray();
        double minA = points.Min(p => p.A), maxA = points.Max(p => p.A), minB = points.Min(p => p.B), maxB = points.Max(p => p.B);
        var visits = new int[height, width];
        foreach (var (a, b) in points)
        {
            var column = maxA == minA ? width / 2 : (int)Math.Round((a - minA) / (maxA - minA) * (width - 1));
            var row = maxB == minB ? height / 2 : (int)Math.Round((maxB - b) / (maxB - minB) * (height - 1));
            visits[row, column]++;
        }

        var busiest = Math.Max(1, visits.Cast<int>().Max());
        var lines = new List<string>();
        for (var y = 0; y < height; y++)
        {
            var line = new char[width];
            for (var x = 0; x < width; x++)
            {
                var count = visits[y, x];
                line[x] = count == 0 ? ' ' : Shades[1 + Math.Min(Shades.Length - 2, (count - 1) * (Shades.Length - 1) / busiest)];
            }

            lines.Add(new string(line).TrimEnd());
        }

        return lines;
    }
}
