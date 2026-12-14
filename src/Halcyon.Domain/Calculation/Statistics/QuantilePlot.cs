namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>A normal quantile-quantile plot: each sorted value paired with the value a perfectly normal sample would have at the same rank. Points on a straight line mean the data is normal; a curve shows skew or heavy tails.</summary>
internal sealed class QuantilePlot
{
    private QuantilePlot(IReadOnlyList<(double X, double Y)> points, double slope, double intercept, double correlation)
    {
        Points = points;
        Slope = slope;
        Intercept = intercept;
        Correlation = correlation;
    }

    /// <summary>Gets the points: the theoretical standard-normal quantile (X) and the sample value (Y), in increasing order.</summary>
    public IReadOnlyList<(double X, double Y)> Points { get; }

    /// <summary>Gets the slope of the reference line through the quartiles (the data's robust spread).</summary>
    public double Slope { get; }

    /// <summary>Gets the intercept of the reference line (the data's robust centre).</summary>
    public double Intercept { get; }

    /// <summary>Gets how straight the plot is, as the correlation of the points (1 is perfectly normal; skewed data is lower).</summary>
    public double Correlation { get; }

    /// <summary>Builds the plot.</summary>
    /// <param name="values">At least 3 values that are not all equal.</param>
    /// <returns>The plot.</returns>
    /// <exception cref="ArgumentException">There are too few values or they are all equal.</exception>
    public static QuantilePlot Of(IReadOnlyList<double> values)
    {
        if (values.Count < 3)
        {
            throw new ArgumentException("Give at least 3 values.");
        }

        var sorted = values.Order().ToList();
        if (sorted[0] == sorted[^1])
        {
            throw new ArgumentException("The values are all equal.");
        }

        var n = sorted.Count;
        var points = sorted.Select((v, i) => (X: Distributions.NormalQuantile((i + 0.5) / n), Y: v)).ToList();
        var z1 = Distributions.NormalQuantile(0.25);
        var z3 = Distributions.NormalQuantile(0.75);
        var q1 = Quantiles.Of(sorted, 0.25);
        var q3 = Quantiles.Of(sorted, 0.75);
        var slope = (q3 - q1) / (z3 - z1);
        if (slope == 0)
        {
            slope = (sorted[^1] - sorted[0]) / (points[^1].X - points[0].X);
        }

        var intercept = q1 - (slope * z1);
        var mx = points.Average(p => p.X);
        var my = points.Average(p => p.Y);
        var sxy = points.Sum(p => (p.X - mx) * (p.Y - my));
        var sxx = points.Sum(p => (p.X - mx) * (p.X - mx));
        var syy = points.Sum(p => (p.Y - my) * (p.Y - my));
        return new QuantilePlot(points, slope, intercept, sxy / Math.Sqrt(sxx * syy));
    }
}
