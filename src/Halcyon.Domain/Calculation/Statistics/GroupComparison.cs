namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The summary of one group of measurements.</summary>
/// <param name="Count">How many values.</param>
/// <param name="Mean">Their average.</param>
/// <param name="StandardDeviation">Their sample standard deviation.</param>
internal sealed record GroupSummary(int Count, double Mean, double StandardDeviation);

/// <summary>The outcome of comparing the means of several groups.</summary>
/// <param name="Groups">The summary of each group, in order.</param>
/// <param name="F">The one-way ANOVA F statistic.</param>
/// <param name="FDegrees">The numerator and denominator degrees of freedom of F.</param>
/// <param name="FPValue">The p-value of F.</param>
/// <param name="Welch">For exactly two groups, Welch's t statistic, its degrees of freedom and its two-sided p-value; otherwise <see langword="null" />.</param>
/// <param name="EtaSquared">The share of the total variance that the group explains, from 0 to 1.</param>
internal sealed record GroupComparisonResult(IReadOnlyList<GroupSummary> Groups, double F, (int Between, int Within) FDegrees, double FPValue, (double T, double Degrees, double PValue)? Welch, double EtaSquared);

/// <summary>Tests whether groups of measurements share a mean: one-way ANOVA for any number of groups and Welch's unequal-variance t-test for two.</summary>
internal static class GroupComparison
{
    /// <summary>Reads groups of numbers, one group per line; blank and <c>#</c> lines are ignored.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The groups in order.</returns>
    /// <exception cref="FormatException">A value is not a number.</exception>
    /// <exception cref="ArgumentException">A line has no or too many values.</exception>
    public static IReadOnlyList<IReadOnlyList<double>> ParseGroups(string text) =>
        text.Split('\n').Where(line => line.Trim().Length > 0 && !line.TrimStart().StartsWith('#')).Select(Signals.SeriesFilter.Parse).ToList();

    /// <summary>Compares the groups.</summary>
    /// <param name="groups">At least two groups of at least two values each.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">There are fewer than two groups, or a group has fewer than two values.</exception>
    public static GroupComparisonResult Compare(IReadOnlyList<IReadOnlyList<double>> groups)
    {
        if (groups.Count < 2)
        {
            throw new ArgumentException("Give at least two groups to compare.");
        }

        if (groups.Any(g => g.Count < 2))
        {
            throw new ArgumentException("Every group needs at least two values.");
        }

        var summaries = groups.Select(Summarize).ToList();
        var total = summaries.Sum(s => s.Count);
        var grand = groups.SelectMany(g => g).Average();
        var between = summaries.Sum(s => s.Count * (s.Mean - grand) * (s.Mean - grand));
        var within = summaries.Sum(s => (s.Count - 1) * s.StandardDeviation * s.StandardDeviation);
        var degrees = (Between: groups.Count - 1, Within: total - groups.Count);
        var f = within == 0 ? (between == 0 ? 0 : double.PositiveInfinity) : between / degrees.Between / (within / degrees.Within);
        var p = double.IsInfinity(f) ? 0 : TestDistributions.FUpperTail(f, degrees.Between, degrees.Within);
        var eta = between + within == 0 ? 0 : between / (between + within);
        return new GroupComparisonResult(summaries, f, degrees, p, groups.Count == 2 ? Welch(summaries[0], summaries[1]) : null, eta);
    }

    private static GroupSummary Summarize(IReadOnlyList<double> values)
    {
        var mean = values.Average();
        var variance = values.Sum(v => (v - mean) * (v - mean)) / (values.Count - 1);
        return new GroupSummary(values.Count, mean, Math.Sqrt(variance));
    }

    private static (double T, double Degrees, double PValue)? Welch(GroupSummary a, GroupSummary b)
    {
        var va = a.StandardDeviation * a.StandardDeviation / a.Count;
        var vb = b.StandardDeviation * b.StandardDeviation / b.Count;
        if (va + vb == 0)
        {
            return null;
        }

        var t = (a.Mean - b.Mean) / Math.Sqrt(va + vb);
        var degrees = (va + vb) * (va + vb) / ((va * va / (a.Count - 1)) + (vb * vb / (b.Count - 1)));
        return (t, degrees, TestDistributions.StudentTwoSided(t, degrees));
    }
}
