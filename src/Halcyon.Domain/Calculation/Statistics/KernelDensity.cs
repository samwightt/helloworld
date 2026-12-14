namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One grid point of a density estimate.</summary>
/// <param name="X">The position.</param>
/// <param name="Density">The estimated probability density at <paramref name="X" />.</param>
internal sealed record DensityPoint(double X, double Density);

/// <summary>A Gaussian kernel density estimate: a smooth alternative to a histogram that places a small bell curve on every observation and adds them up.</summary>
internal sealed class KernelDensity
{
    /// <summary>The most grid points an estimate may be evaluated on.</summary>
    public const int MostPoints = 500;

    private readonly IReadOnlyList<double> values;

    private KernelDensity(IReadOnlyList<double> values, double bandwidth)
    {
        this.values = values;
        Bandwidth = bandwidth;
    }

    /// <summary>Gets the standard deviation of each bell curve; larger values smooth more.</summary>
    public double Bandwidth { get; }

    /// <summary>Builds an estimate.</summary>
    /// <param name="values">At least two observations that are not all equal (unless a bandwidth is given).</param>
    /// <param name="bandwidth">The bandwidth, or 0 for Silverman's rule of thumb.</param>
    /// <returns>The estimate.</returns>
    /// <exception cref="ArgumentException">There are too few values, they are all equal without a bandwidth, or the bandwidth is negative.</exception>
    public static KernelDensity Of(IReadOnlyList<double> values, double bandwidth = 0)
    {
        if (values.Count < 2)
        {
            throw new ArgumentException("Give at least 2 values.");
        }

        if (bandwidth < 0 || !double.IsFinite(bandwidth))
        {
            throw new ArgumentException("The bandwidth must be positive.");
        }

        return new KernelDensity(values, bandwidth > 0 ? bandwidth : Silverman(values));
    }

    /// <summary>Gets the estimated density at a position.</summary>
    /// <param name="x">The position.</param>
    /// <returns>The density, which integrates to 1 over all positions.</returns>
    public double At(double x)
    {
        var sum = 0.0;
        foreach (var value in values)
        {
            var z = (x - value) / Bandwidth;
            sum += Math.Exp(-0.5 * z * z);
        }

        return sum / (values.Count * Bandwidth * Math.Sqrt(2 * Math.PI));
    }

    /// <summary>Evaluates the estimate on an even grid that extends three bandwidths past the data.</summary>
    /// <param name="points">How many grid points (2 to <see cref="MostPoints" />).</param>
    /// <returns>The grid, in increasing order.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="points" /> is out of range.</exception>
    public IReadOnlyList<DensityPoint> Grid(int points)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(points, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(points, MostPoints);
        var low = values.Min() - (3 * Bandwidth);
        var step = (values.Max() + (3 * Bandwidth) - low) / (points - 1);
        return [.. Enumerable.Range(0, points).Select(i => new DensityPoint(low + (i * step), At(low + (i * step))))];
    }

    private static double Silverman(IReadOnlyList<double> values)
    {
        var mean = values.Average();
        var deviation = Math.Sqrt(values.Sum(v => (v - mean) * (v - mean)) / (values.Count - 1));
        var sorted = values.Order().ToList();
        var iqr = Quantile(sorted, 0.75) - Quantile(sorted, 0.25);
        var spread = iqr > 0 ? Math.Min(deviation, iqr / 1.34) : deviation;
        if (spread <= 0)
        {
            throw new ArgumentException("The values are all equal; give a bandwidth.");
        }

        return 0.9 * spread * Math.Pow(values.Count, -0.2);
    }

    private static double Quantile(List<double> sorted, double q)
    {
        var position = q * (sorted.Count - 1);
        var lower = (int)Math.Floor(position);
        var upper = Math.Min(lower + 1, sorted.Count - 1);
        return sorted[lower] + ((position - lower) * (sorted[upper] - sorted[lower]));
    }
}
