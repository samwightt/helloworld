namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One group's summary in a Kruskal-Wallis test.</summary>
/// <param name="Count">How many values the group has.</param>
/// <param name="Median">The group's median.</param>
/// <param name="MeanRank">The average rank of the group's values among all values (1 is the smallest).</param>
internal sealed record RankedGroup(int Count, double Median, double MeanRank);

/// <summary>The outcome of a Kruskal-Wallis test.</summary>
/// <param name="Groups">One summary per group, in input order.</param>
/// <param name="H">The tie-corrected H statistic.</param>
/// <param name="Degrees">The degrees of freedom: groups minus one.</param>
/// <param name="PValue">The p-value (chi-square approximation).</param>
/// <param name="EpsilonSquared">The effect size: the share of rank variance the groups explain, from 0 to 1.</param>
internal sealed record KruskalWallisResult(IReadOnlyList<RankedGroup> Groups, double H, int Degrees, double PValue, double EpsilonSquared);

/// <summary>The Kruskal-Wallis test: a rank-based one-way ANOVA for any number of groups, with no normality assumption.</summary>
internal static class KruskalWallis
{
    /// <summary>Compares groups.</summary>
    /// <param name="groups">At least two groups of at least two values each.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">There are too few groups or values, or every value is identical.</exception>
    public static KruskalWallisResult Test(IReadOnlyList<IReadOnlyList<double>> groups)
    {
        if (groups.Count < 2)
        {
            throw new ArgumentException("Give at least 2 groups, one per line.");
        }

        if (groups.Any(g => g.Count < 2))
        {
            throw new ArgumentException("Each group needs at least 2 values.");
        }

        var pooled = groups.SelectMany((g, index) => g.Select(v => (Value: v, Group: index))).OrderBy(x => x.Value).ToList();
        double n = pooled.Count;
        var rankSums = new double[groups.Count];
        var tieTerm = 0.0;
        for (var i = 0; i < pooled.Count;)
        {
            var j = i;
            while (j < pooled.Count && pooled[j].Value == pooled[i].Value)
            {
                j++;
            }

            var rank = (i + 1 + j) / 2.0;
            for (var k = i; k < j; k++)
            {
                rankSums[pooled[k].Group] += rank;
            }

            double ties = j - i;
            tieTerm += (ties * ties * ties) - ties;
            i = j;
        }

        var correction = 1 - (tieTerm / ((n * n * n) - n));
        if (correction <= 0)
        {
            throw new ArgumentException("Every value is identical, so the test is undefined.");
        }

        var h = ((12 / (n * (n + 1)) * Enumerable.Range(0, groups.Count).Sum(g => rankSums[g] * rankSums[g] / groups[g].Count)) - (3 * (n + 1))) / correction;
        h = Math.Max(h, 0);
        var degrees = groups.Count - 1;
        var summaries = Enumerable.Range(0, groups.Count).Select(g => new RankedGroup(groups[g].Count, Quantiles.Median(groups[g]), rankSums[g] / groups[g].Count)).ToList();
        return new KruskalWallisResult(summaries, h, degrees, TestDistributions.ChiSquareUpperTail(h, degrees), Math.Clamp(h / (n - 1), 0, 1));
    }
}
