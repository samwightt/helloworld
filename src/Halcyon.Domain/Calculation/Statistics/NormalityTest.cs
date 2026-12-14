namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The outcome of a Jarque-Bera normality test.</summary>
/// <param name="Count">The number of values.</param>
/// <param name="Skewness">How lopsided the data is: 0 for symmetric, positive for a long right tail.</param>
/// <param name="ExcessKurtosis">How heavy the tails are compared with a normal distribution: 0 for normal, positive for heavy tails.</param>
/// <param name="Statistic">The Jarque-Bera statistic.</param>
/// <param name="PValue">The p-value of the hypothesis that the data is normal (chi-square, 2 degrees of freedom).</param>
internal sealed record NormalityResult(int Count, double Skewness, double ExcessKurtosis, double Statistic, double PValue);

/// <summary>Tests whether data could plausibly come from a normal distribution, by its skewness and kurtosis.</summary>
internal static class NormalityTest
{
    /// <summary>The fewest values the test accepts.</summary>
    public const int LeastValues = 8;

    /// <summary>Runs the Jarque-Bera test.</summary>
    /// <param name="values">At least <see cref="LeastValues" /> values that are not all equal.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">There are too few values or they are all equal.</exception>
    public static NormalityResult Jarque(IReadOnlyList<double> values)
    {
        if (values.Count < LeastValues)
        {
            throw new ArgumentException($"Give at least {LeastValues} values.");
        }

        double n = values.Count;
        var mean = values.Average();
        var m2 = values.Sum(v => Math.Pow(v - mean, 2)) / n;
        if (m2 <= 0)
        {
            throw new ArgumentException("The values are all equal, so normality cannot be tested.");
        }

        var m3 = values.Sum(v => Math.Pow(v - mean, 3)) / n;
        var m4 = values.Sum(v => Math.Pow(v - mean, 4)) / n;
        var skew = m3 / Math.Pow(m2, 1.5);
        var kurtosis = (m4 / (m2 * m2)) - 3;
        var statistic = n / 6 * ((skew * skew) + (kurtosis * kurtosis / 4));
        return new NormalityResult(values.Count, skew, kurtosis, statistic, TestDistributions.ChiSquareUpperTail(statistic, 2));
    }
}
