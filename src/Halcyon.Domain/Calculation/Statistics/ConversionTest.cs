namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The outcome of comparing two conversion rates.</summary>
/// <param name="RateA">The first group's rate, from 0 to 1.</param>
/// <param name="RateB">The second group's rate, from 0 to 1.</param>
/// <param name="Lift">The relative change from A to B (B over A, minus 1); infinity when A's rate is 0 and B's is not, and 0 when both are 0.</param>
/// <param name="Z">The two-proportion z statistic for the difference.</param>
/// <param name="PValue">The two-sided p-value of that statistic: the chance of a difference this large if the groups really convert equally.</param>
/// <param name="LowDifference">The low end of the 95% confidence interval for the difference of the rates (B minus A).</param>
/// <param name="HighDifference">The high end of that interval.</param>
/// <param name="ChanceBBeatsA">The Bayesian probability that B's true rate is higher than A's, from uniform priors.</param>
internal sealed record ConversionResult(double RateA, double RateB, double Lift, double Z, double PValue, double LowDifference, double HighDifference, double ChanceBBeatsA);

/// <summary>A/B testing of two conversion rates, both with the classical two-proportion z-test and with a Bayesian comparison of beta posteriors.</summary>
internal static class ConversionTest
{
    /// <summary>The most trials in one group.</summary>
    public const int MostTrials = 1_000_000_000;

    /// <summary>The fewest posterior draws.</summary>
    public const int LeastDraws = 100;

    /// <summary>The most posterior draws.</summary>
    public const int MostDraws = 1_000_000;

    /// <summary>Compares two groups.</summary>
    /// <param name="successesA">The conversions in group A.</param>
    /// <param name="trialsA">The visitors in group A, at least 1.</param>
    /// <param name="successesB">The conversions in group B.</param>
    /// <param name="trialsB">The visitors in group B, at least 1.</param>
    /// <param name="draws">The posterior samples for the Bayesian chance, from <see cref="LeastDraws" /> to <see cref="MostDraws" />.</param>
    /// <param name="random">The source of randomness for the draws.</param>
    /// <returns>The comparison.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A count is out of range, or a group has more conversions than visitors.</exception>
    public static ConversionResult Compare(long successesA, long trialsA, long successesB, long trialsB, int draws, Random random)
    {
        Check(successesA, trialsA);
        Check(successesB, trialsB);
        ArgumentOutOfRangeException.ThrowIfLessThan(draws, LeastDraws);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(draws, MostDraws);
        ArgumentNullException.ThrowIfNull(random);
        double pa = (double)successesA / trialsA, pb = (double)successesB / trialsB;
        var pooled = (double)(successesA + successesB) / (trialsA + trialsB);
        var pooledError = Math.Sqrt(pooled * (1 - pooled) * ((1.0 / trialsA) + (1.0 / trialsB)));
        var z = pooledError == 0 ? 0 : (pb - pa) / pooledError;
        var error = Math.Sqrt((pa * (1 - pa) / trialsA) + (pb * (1 - pb) / trialsB));
        var wins = 0;
        for (var i = 0; i < draws; i++)
        {
            if (Distributions.Beta(1 + successesB, 1 + trialsB - successesB, random) > Distributions.Beta(1 + successesA, 1 + trialsA - successesA, random))
            {
                wins++;
            }
        }

        var lift = pa == 0 ? (pb == 0 ? 0 : double.PositiveInfinity) : (pb / pa) - 1;
        return new ConversionResult(pa, pb, lift, z, Distributions.Erfc(Math.Abs(z) / Math.Sqrt(2)), pb - pa - (1.959964 * error), pb - pa + (1.959964 * error), (double)wins / draws);
    }

    private static void Check(long successes, long trials)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(trials, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trials, MostTrials);
        ArgumentOutOfRangeException.ThrowIfNegative(successes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(successes, trials);
    }
}
