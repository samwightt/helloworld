namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The outcome of the Mann–Kendall trend test.</summary>
/// <param name="Count">How many values.</param>
/// <param name="S">The Mann–Kendall statistic: later-larger pairs minus later-smaller pairs.</param>
/// <param name="Tau">Kendall's tau, S as a share of all pairs, from -1 (always falling) to 1 (always rising).</param>
/// <param name="Z">The normal approximation of S, continuity-corrected and adjusted for ties.</param>
/// <param name="PValue">The two-sided p-value: the chance of a trend this strong in a series with none.</param>
/// <param name="Slope">Sen's slope: the median change per step over every pair of values, which outliers barely move.</param>
internal sealed record TrendResult(int Count, long S, double Tau, double Z, double PValue, double Slope);

/// <summary>The Mann–Kendall test for a monotonic trend in a series, with Sen's robust slope. It makes no assumption that the data are normal or the trend straight.</summary>
internal static class TrendTest
{
    /// <summary>The fewest values.</summary>
    public const int LeastValues = 4;

    /// <summary>The most values (the test compares every pair).</summary>
    public const int MostValues = 5000;

    /// <summary>Tests a series for a trend.</summary>
    /// <param name="values">The series in time order, from <see cref="LeastValues" /> to <see cref="MostValues" /> values.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">The series is too short or too long.</exception>
    public static TrendResult Of(IReadOnlyList<double> values)
    {
        var n = values.Count;
        if (n is < LeastValues or > MostValues)
        {
            throw new ArgumentException($"Give {LeastValues} to {MostValues} values, not {n}.");
        }

        long s = 0;
        var slopes = new List<double>(n * (n - 1) / 2);
        for (var i = 0; i < n - 1; i++)
        {
            for (var j = i + 1; j < n; j++)
            {
                s += Math.Sign(values[j] - values[i]);
                slopes.Add((values[j] - values[i]) / (j - i));
            }
        }

        var variance = (n * (n - 1.0) * ((2 * n) + 5) / 18) - values.GroupBy(v => v).Sum(g => g.Count() is var t && t > 1 ? t * (t - 1.0) * ((2 * t) + 5) / 18 : 0);
        var z = variance <= 0 ? 0 : (s - Math.Sign(s)) / Math.Sqrt(variance);
        var p = 2 * (1 - Distributions.NormalCdf(Math.Abs(z)));
        slopes.Sort();
        return new TrendResult(n, s, s / (n * (n - 1) / 2.0), z, Math.Min(1, p), OutlierDetector.Quantile(slopes, 0.5));
    }
}
