namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The outcome of a Mann-Whitney U test.</summary>
/// <param name="U">The smaller of the two U statistics.</param>
/// <param name="Z">The normal-approximation z score of the first sample's U (with continuity and tie corrections).</param>
/// <param name="PValue">The two-sided p-value.</param>
/// <param name="ProbabilityOfSuperiority">The chance a random value from the first sample exceeds one from the second (ties count half); 0.5 means no difference.</param>
/// <param name="RankBiserial">The rank-biserial correlation, from -1 to 1: twice the probability of superiority minus one.</param>
/// <param name="FirstMedian">The first sample's median.</param>
/// <param name="SecondMedian">The second sample's median.</param>
internal sealed record MannWhitneyResult(double U, double Z, double PValue, double ProbabilityOfSuperiority, double RankBiserial, double FirstMedian, double SecondMedian);

/// <summary>The Mann-Whitney U (Wilcoxon rank-sum) test: a rank-based comparison of two samples that assumes nothing about their distributions.</summary>
internal static class MannWhitney
{
    /// <summary>Compares two samples.</summary>
    /// <param name="first">The first sample (at least 2 values).</param>
    /// <param name="second">The second sample (at least 2 values).</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">A sample is too small or every value is identical.</exception>
    public static MannWhitneyResult Test(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        if (first.Count < 2 || second.Count < 2)
        {
            throw new ArgumentException("Each sample needs at least 2 values.");
        }

        double n1 = first.Count, n2 = second.Count, n = n1 + n2;
        var pooled = first.Select(v => (Value: v, First: true)).Concat(second.Select(v => (Value: v, First: false))).OrderBy(x => x.Value).ToList();
        var rankSum = 0.0;
        var tieTerm = 0.0;
        for (var i = 0; i < pooled.Count;)
        {
            var j = i;
            while (j < pooled.Count && pooled[j].Value == pooled[i].Value)
            {
                j++;
            }

            var rank = (i + 1 + j) / 2.0;
            rankSum += rank * pooled.Skip(i).Take(j - i).Count(x => x.First);
            var ties = (double)(j - i);
            tieTerm += (ties * ties * ties) - ties;
            i = j;
        }

        var u1 = rankSum - (n1 * (n1 + 1) / 2);
        var u2 = (n1 * n2) - u1;
        var variance = n1 * n2 / 12 * ((n + 1) - (tieTerm / (n * (n - 1))));
        if (variance <= 0)
        {
            throw new ArgumentException("Every value is identical, so the test is undefined.");
        }

        var centre = n1 * n2 / 2;
        var deviation = u1 - centre;
        var z = (Math.Abs(deviation) - 0.5) / Math.Sqrt(variance);
        z = Math.Max(z, 0);
        var p = Math.Min(1, 2 * (1 - Distributions.NormalCdf(z)));
        var superiority = u1 / (n1 * n2);
        return new MannWhitneyResult(Math.Min(u1, u2), Math.Sign(deviation) * z, p, superiority, (2 * superiority) - 1, Quantiles.Median(first), Quantiles.Median(second));
    }
}
