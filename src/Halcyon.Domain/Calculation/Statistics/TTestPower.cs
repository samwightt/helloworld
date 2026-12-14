namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The recommended sample size for a t-test, and the power it gives.</summary>
/// <param name="PerGroup">The values needed in each group (or in the single sample).</param>
/// <param name="Power">The chance of detecting the effect with that many values.</param>
internal sealed record TTestPlan(int PerGroup, double Power);

/// <summary>Power analysis for t-tests: how many values you need to reliably detect an effect, or how likely a given sample is to detect it.</summary>
internal static class TTestPower
{
    /// <summary>The largest sample size searched.</summary>
    public const int MostPerGroup = 1_000_000;

    /// <summary>Gets the chance a two-sided t-test detects a true effect.</summary>
    /// <param name="perGroup">The values per group (at least 2).</param>
    /// <param name="effect">Cohen's d, the true difference in standard deviations (sign ignored, must be nonzero).</param>
    /// <param name="alpha">The significance level, strictly between 0 and 1.</param>
    /// <param name="twoSample">Whether two groups are compared; false for one sample (or paired differences).</param>
    /// <returns>The power, from 0 to 1.</returns>
    /// <exception cref="ArgumentException">An argument is out of range.</exception>
    public static double Power(int perGroup, double effect, double alpha, bool twoSample)
    {
        if (perGroup < 2 || !(alpha > 0 && alpha < 1) || effect == 0 || !double.IsFinite(effect))
        {
            throw new ArgumentException("Give at least 2 values per group, an effect other than 0 and an alpha between 0 and 1.");
        }

        var degrees = twoSample ? (2.0 * perGroup) - 2 : perGroup - 1;
        var noncentrality = Math.Abs(effect) * Math.Sqrt(twoSample ? perGroup / 2.0 : perGroup);
        var critical = TTest.CriticalValue(degrees, 1 - alpha);
        var shift = noncentrality * (1 - (1 / (4 * degrees)));
        var scale = Math.Sqrt(1 + (critical * critical / (2 * degrees)));
        return Math.Clamp(Distributions.NormalCdf((shift - critical) / scale) + Distributions.NormalCdf((-shift - critical) / scale), 0, 1);
    }

    /// <summary>Finds the smallest sample size that reaches a target power.</summary>
    /// <param name="effect">Cohen's d, the true difference in standard deviations.</param>
    /// <param name="alpha">The significance level.</param>
    /// <param name="power">The target power, strictly between alpha and 1.</param>
    /// <param name="twoSample">Whether two groups are compared.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="ArgumentException">An argument is out of range, or the effect is too small to detect within <see cref="MostPerGroup" /> values.</exception>
    public static TTestPlan Plan(double effect, double alpha, double power, bool twoSample)
    {
        if (!(power > alpha && power < 1))
        {
            throw new ArgumentException("The power must be between alpha and 1.");
        }

        Power(2, effect, alpha, twoSample);
        int low = 2, high = 4;
        while (Power(high, effect, alpha, twoSample) < power)
        {
            low = high;
            high *= 2;
            if (high > MostPerGroup)
            {
                throw new ArgumentException("The effect is too small to detect with a practical sample size.");
            }
        }

        while (low < high)
        {
            var middle = low + ((high - low) / 2);
            if (Power(middle, effect, alpha, twoSample) >= power)
            {
                high = middle;
            }
            else
            {
                low = middle + 1;
            }
        }

        return new TTestPlan(low, Power(low, effect, alpha, twoSample));
    }
}
