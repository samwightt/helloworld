namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>Order statistics shared by the statistics classes: quantiles by linear interpolation, with the median and interquartile range built on them.</summary>
internal static class Quantiles
{
    /// <summary>Computes a quantile by linear interpolation between the closest ranks.</summary>
    /// <param name="sorted">The values in ascending order (at least one).</param>
    /// <param name="fraction">The quantile, from 0 to 1.</param>
    /// <returns>The quantile.</returns>
    public static double Of(IReadOnlyList<double> sorted, double fraction)
    {
        var position = fraction * (sorted.Count - 1);
        var below = (int)Math.Floor(position);
        var above = Math.Min(below + 1, sorted.Count - 1);
        return sorted[below] + ((position - below) * (sorted[above] - sorted[below]));
    }

    /// <summary>Computes the median of values in any order.</summary>
    /// <param name="values">At least one value.</param>
    /// <returns>The middle value, or the mean of the middle two.</returns>
    public static double Median(IEnumerable<double> values) => Of([.. values.Order()], 0.5);

    /// <summary>Computes the interquartile range: the spread of the middle half of the data.</summary>
    /// <param name="sorted">The values in ascending order (at least one).</param>
    /// <returns>The third quartile minus the first.</returns>
    public static double InterquartileRange(IReadOnlyList<double> sorted) => Of(sorted, 0.75) - Of(sorted, 0.25);
}
