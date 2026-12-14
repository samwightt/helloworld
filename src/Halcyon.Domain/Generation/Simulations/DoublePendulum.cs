using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>A double pendulum of two unit masses on unit rods in unit gravity of 9.81, released at rest from two angles and integrated with fourth-order Runge-Kutta. For large swings it is chaotic: a tiny change in the start soon gives a completely different motion.</summary>
internal sealed class DoublePendulum
{
    /// <summary>The most simulated seconds.</summary>
    public const double MostSeconds = 600;

    /// <summary>The smallest side of the drawing.</summary>
    public const int LeastSide = 12;

    /// <summary>The largest side of the drawing.</summary>
    public const int MostSide = 200;

    /// <summary>The acceleration due to gravity.</summary>
    public const double Gravity = 9.81;

    /// <summary>The time step.</summary>
    public const double Step = 0.002;

    private DoublePendulum(IReadOnlyList<(double X, double Y)> tip, IReadOnlyList<double> energy, double seconds)
    {
        Tip = tip;
        Energy = energy;
        Seconds = seconds;
    }

    /// <summary>Gets the position of the lower mass after each sampled step (x to the right, y up, the pivot at the origin).</summary>
    public IReadOnlyList<(double X, double Y)> Tip { get; }

    /// <summary>Gets the total energy (kinetic plus potential) at each sample, which should stay constant.</summary>
    public IReadOnlyList<double> Energy { get; }

    /// <summary>Gets the simulated time.</summary>
    public double Seconds { get; }

    /// <summary>Gets the time between samples.</summary>
    public double SampleInterval => Seconds / (Tip.Count - 1);

    /// <summary>Releases the pendulum at rest.</summary>
    /// <param name="firstDegrees">The angle of the upper rod from hanging straight down, in degrees.</param>
    /// <param name="secondDegrees">The angle of the lower rod from straight down, in degrees.</param>
    /// <param name="seconds">How long to simulate, above 0 and at most <see cref="MostSeconds" />.</param>
    /// <returns>The motion, sampled every 0.02 seconds.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The duration is out of range.</exception>
    /// <exception cref="ArgumentException">An angle is not finite.</exception>
    public static DoublePendulum Release(double firstDegrees, double secondDegrees, double seconds)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(seconds, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(seconds, MostSeconds);
        if (!double.IsFinite(firstDegrees) || !double.IsFinite(secondDegrees))
        {
            throw new ArgumentException("The angles must be finite numbers.");
        }

        double[] state = [firstDegrees * Math.PI / 180, secondDegrees * Math.PI / 180, 0, 0];
        var steps = (int)Math.Round(seconds / Step);
        var tip = new List<(double X, double Y)> { TipOf(state) };
        var energy = new List<double> { EnergyOf(state) };
        for (var step = 1; step <= steps; step++)
        {
            state = Advance(state);
            if (step % 10 == 0)
            {
                tip.Add(TipOf(state));
                energy.Add(EnergyOf(state));
            }
        }

        return new DoublePendulum(tip, energy, steps / 10 * 10 * Step);
    }

    /// <summary>Finds when this pendulum and another first drifted more than a distance apart.</summary>
    /// <param name="other">The other pendulum, run for at least as long.</param>
    /// <param name="distance">The separation between the two lower masses that counts as having diverged.</param>
    /// <returns>The time in seconds, or <see langword="null" /> if they stayed together.</returns>
    public double? DivergenceTime(DoublePendulum other, double distance)
    {
        var samples = Math.Min(Tip.Count, other.Tip.Count);
        for (var i = 0; i < samples; i++)
        {
            if (Math.Sqrt(Math.Pow(Tip[i].X - other.Tip[i].X, 2) + Math.Pow(Tip[i].Y - other.Tip[i].Y, 2)) > distance)
            {
                return i * SampleInterval;
            }
        }

        return null;
    }

    /// <summary>Draws the path of the lower mass, with the other pendulum's path too when given.</summary>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <param name="twin">A second pendulum to overlay, or <see langword="null" />.</param>
    /// <returns>The picture: this path as <c>o</c>, the twin's as <c>x</c> (and <c>*</c> where they coincide), the start as <c>S</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range.</exception>
    public IReadOnlyList<string> Render(int width, int height, DoublePendulum? twin = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        // The lower mass stays within 2 units of the pivot; a column spans half the distance of a row.
        var halfHeight = Math.Max(2.05, 2.05 * 2 * height / width);
        var halfWidth = halfHeight * width / (2.0 * height);
        var canvas = new PlotCanvas(width, height, -halfWidth, halfWidth, -halfHeight, halfHeight);
        foreach (var (x, y) in Tip)
        {
            canvas.Put(x, y, 'o');
        }

        if (twin is not null)
        {
            foreach (var (x, y) in twin.Tip)
            {
                canvas.Put(x, y, canvas.CharAt(x, y) == 'o' ? '*' : 'x');
            }
        }

        canvas.Put(0, 0, '+');
        canvas.Put(Tip[0].X, Tip[0].Y, 'S');
        return canvas.Lines();
    }

    private static (double X, double Y) TipOf(double[] s) => (Math.Sin(s[0]) + Math.Sin(s[1]), -Math.Cos(s[0]) - Math.Cos(s[1]));

    private static double EnergyOf(double[] s)
    {
        double a = s[0], b = s[1], wa = s[2], wb = s[3];
        var kinetic = wa * wa + 0.5 * wb * wb + wa * wb * Math.Cos(a - b);
        var potential = -Gravity * (2 * Math.Cos(a) + Math.Cos(b));
        return kinetic + potential;
    }

    private static double[] Derivative(double[] s)
    {
        double a = s[0], b = s[1], wa = s[2], wb = s[3];
        var d = a - b;
        var denominator = 3 - Math.Cos(2 * d);
        var alpha = (-Gravity * 3 * Math.Sin(a) - Gravity * Math.Sin(a - 2 * b) - 2 * Math.Sin(d) * (wb * wb + wa * wa * Math.Cos(d))) / denominator;
        var beta = 2 * Math.Sin(d) * (2 * wa * wa + 2 * Gravity * Math.Cos(a) + wb * wb * Math.Cos(d)) / denominator;
        return [wa, wb, alpha, beta];
    }

    private static double[] Nudge(double[] s, double[] k, double h) => [s[0] + k[0] * h, s[1] + k[1] * h, s[2] + k[2] * h, s[3] + k[3] * h];

    private static double[] Advance(double[] s)
    {
        var k1 = Derivative(s);
        var k2 = Derivative(Nudge(s, k1, Step / 2));
        var k3 = Derivative(Nudge(s, k2, Step / 2));
        var k4 = Derivative(Nudge(s, k3, Step));
        return [.. Enumerable.Range(0, 4).Select(i => s[i] + Step / 6 * (k1[i] + 2 * k2[i] + 2 * k3[i] + k4[i]))];
    }
}
