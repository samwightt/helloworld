namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>How to correct a batch of p-values for having run many tests.</summary>
internal enum CorrectionMethod
{
    /// <summary>Multiply each p-value by the number of tests (controls the family-wise error rate; very conservative).</summary>
    Bonferroni,

    /// <summary>Holm's step-down procedure (controls the family-wise error rate; never worse than Bonferroni).</summary>
    Holm,

    /// <summary>Benjamini-Hochberg (controls the false discovery rate; the most powerful).</summary>
    BenjaminiHochberg,
}

/// <summary>One p-value before and after correction.</summary>
/// <param name="Index">The zero-based position of the p-value in the input.</param>
/// <param name="PValue">The raw p-value.</param>
/// <param name="Adjusted">The adjusted p-value, never below the raw one and never above 1.</param>
internal sealed record AdjustedPValue(int Index, double PValue, double Adjusted);

/// <summary>Corrections for multiple comparisons: run twenty tests at 5% and one is expected to "succeed" by luck, so the p-values need adjusting.</summary>
internal static class MultipleComparisons
{
    /// <summary>Gets the most p-values accepted.</summary>
    public const int MostPValues = 100_000;

    /// <summary>Adjusts p-values.</summary>
    /// <param name="pValues">The raw p-values, each from 0 to 1.</param>
    /// <param name="method">The correction.</param>
    /// <returns>The adjusted values, in input order.</returns>
    /// <exception cref="ArgumentException">There are no p-values, too many, or one is outside 0 to 1.</exception>
    public static IReadOnlyList<AdjustedPValue> Adjust(IReadOnlyList<double> pValues, CorrectionMethod method)
    {
        if (pValues.Count == 0 || pValues.Count > MostPValues)
        {
            throw new ArgumentException($"Give 1 to {MostPValues} p-values.");
        }

        if (pValues.Any(p => !(p >= 0 && p <= 1)))
        {
            throw new ArgumentException("Every p-value must be between 0 and 1.");
        }

        var m = pValues.Count;
        var order = Enumerable.Range(0, m).OrderBy(i => pValues[i]).ToArray();
        var adjusted = new double[m];
        switch (method)
        {
            case CorrectionMethod.Bonferroni:
                for (var i = 0; i < m; i++)
                {
                    adjusted[i] = Math.Min(1, pValues[i] * m);
                }

                break;
            case CorrectionMethod.Holm:
                var running = 0.0;
                for (var rank = 0; rank < m; rank++)
                {
                    running = Math.Max(running, Math.Min(1, pValues[order[rank]] * (m - rank)));
                    adjusted[order[rank]] = running;
                }

                break;
            default:
                var floor = 1.0;
                for (var rank = m - 1; rank >= 0; rank--)
                {
                    floor = Math.Min(floor, pValues[order[rank]] * m / (rank + 1));
                    adjusted[order[rank]] = floor;
                }

                break;
        }

        return [.. Enumerable.Range(0, m).Select(i => new AdjustedPValue(i, pValues[i], adjusted[i]))];
    }
}
