namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One pair of groups compared.</summary>
/// <param name="First">The zero-based index of the first group.</param>
/// <param name="Second">The zero-based index of the second group.</param>
/// <param name="Difference">The first group's mean minus the second's.</param>
/// <param name="PValue">The raw two-sided p-value of Welch's t-test.</param>
/// <param name="Adjusted">The p-value after correcting for how many pairs were compared.</param>
/// <param name="Low">The lower end of the confidence interval of the difference.</param>
/// <param name="High">The upper end of the confidence interval of the difference.</param>
internal sealed record PairComparison(int First, int Second, double Difference, double PValue, double Adjusted, double Low, double High);

/// <summary>Follow-up to an ANOVA: which groups actually differ, found by comparing every pair with Welch's t-test and correcting the p-values for the number of comparisons.</summary>
internal static class PairwiseComparisons
{
    /// <summary>The most groups compared (which allows 1225 pairs).</summary>
    public const int MostGroups = 50;

    /// <summary>Compares every pair of groups.</summary>
    /// <param name="groups">Between 2 and <see cref="MostGroups" /> groups of at least 2 values each.</param>
    /// <param name="method">How to correct the p-values.</param>
    /// <param name="confidence">The confidence level of the intervals, between 0 and 1.</param>
    /// <returns>One comparison per pair, in group order.</returns>
    /// <exception cref="ArgumentException">There are too few or too many groups, a group is too small or has no variance, or the confidence is out of range.</exception>
    public static IReadOnlyList<PairComparison> Compare(IReadOnlyList<IReadOnlyList<double>> groups, CorrectionMethod method, double confidence = 0.95)
    {
        if (groups.Count < 2 || groups.Count > MostGroups)
        {
            throw new ArgumentException($"Give between 2 and {MostGroups} groups, one per line.");
        }

        var pairs = new List<(int, int, TTestResult)>();
        for (var i = 0; i < groups.Count; i++)
        {
            for (var j = i + 1; j < groups.Count; j++)
            {
                pairs.Add((i, j, TTest.Run([groups[i], groups[j]], TTestKind.Welch, 0, confidence)));
            }
        }

        var adjusted = MultipleComparisons.Adjust([.. pairs.Select(p => p.Item3.PValue)], method);
        return [.. pairs.Select((p, k) => new PairComparison(p.Item1, p.Item2, p.Item3.Difference, p.Item3.PValue, adjusted[k].Adjusted, p.Item3.Low, p.Item3.High))];
    }
}
