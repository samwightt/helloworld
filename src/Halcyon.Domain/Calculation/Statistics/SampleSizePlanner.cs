namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The sample size an A/B test needs: how many visitors each group must have for a real lift to be detected with the wanted confidence and power.</summary>
internal static class SampleSizePlanner
{
    /// <summary>Works out the visitors needed in each group for a two-sided two-proportion z-test.</summary>
    /// <param name="baseline">The control group's conversion rate, strictly between 0 and 1.</param>
    /// <param name="relativeLift">The smallest relative improvement worth detecting (0.2 means 20% more conversions than the baseline); not zero, and the improved rate must stay strictly between 0 and 1.</param>
    /// <param name="alpha">The chance of a false alarm, strictly between 0 and 0.5.</param>
    /// <param name="power">The chance of detecting a real lift of that size, strictly between alpha and 1.</param>
    /// <returns>The whole number of visitors needed in each of the two groups.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its range.</exception>
    public static long PerGroup(double baseline, double relativeLift, double alpha, double power)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(baseline, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(baseline, 1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(alpha, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(alpha, 0.5);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(power, alpha);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(power, 1);
        ArgumentOutOfRangeException.ThrowIfEqual(relativeLift, 0);
        var improved = baseline * (1 + relativeLift);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(improved, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(improved, 1);
        var mean = (baseline + improved) / 2;
        var spread = (Distributions.NormalQuantile(1 - (alpha / 2)) * Math.Sqrt(2 * mean * (1 - mean)))
            + (Distributions.NormalQuantile(power) * Math.Sqrt((baseline * (1 - baseline)) + (improved * (1 - improved))));
        return (long)Math.Ceiling(spread * spread / ((improved - baseline) * (improved - baseline)));
    }
}
