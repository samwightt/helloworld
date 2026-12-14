namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One bin of a histogram.</summary>
/// <param name="Low">The inclusive low edge.</param>
/// <param name="High">The high edge, inclusive only for the last bin.</param>
/// <param name="Count">How many values fell in the bin.</param>
internal sealed record HistogramBin(double Low, double High, int Count);

/// <summary>Counts a series into equal-width bins.</summary>
internal static class Histogram
{
    /// <summary>The most bins.</summary>
    public const int MostBins = 200;

    /// <summary>Bins a series.</summary>
    /// <param name="values">The series, not empty.</param>
    /// <param name="bins">How many bins, from 1 to <see cref="MostBins" />, or <see langword="null" /> to choose with <see cref="SuggestBins" />.</param>
    /// <returns>The bins in ascending order; together they hold every value.</returns>
    /// <exception cref="ArgumentException">The series is empty or the bin count is out of range.</exception>
    public static IReadOnlyList<HistogramBin> Of(IReadOnlyList<double> values, int? bins = null)
    {
        if (values.Count == 0)
        {
            throw new ArgumentException("Give at least one value to count.");
        }

        var count = bins ?? SuggestBins(values);
        if (count is < 1 or > MostBins)
        {
            throw new ArgumentException($"Use 1 to {MostBins} bins.");
        }

        var min = values.Min();
        var width = (values.Max() - min) / count;
        var counts = new int[count];
        foreach (var value in values)
        {
            counts[width == 0 ? 0 : Math.Min(count - 1, (int)((value - min) / width))]++;
        }

        return counts.Select((n, i) => new HistogramBin(min + (i * width), min + ((i + 1) * width), n)).ToList();
    }

    /// <summary>Chooses a bin count by the Freedman–Diaconis rule (bin width 2·IQR/∛n), falling back to Sturges' rule (1 + log₂ n) when the quartiles coincide.</summary>
    /// <param name="values">The series, not empty.</param>
    /// <returns>A bin count from 1 to 60.</returns>
    public static int SuggestBins(IReadOnlyList<double> values)
    {
        var sorted = values.Order().ToList();
        var iqr = OutlierDetector.Quantile(sorted, 0.75) - OutlierDetector.Quantile(sorted, 0.25);
        var span = sorted[^1] - sorted[0];
        var suggestion = iqr > 0 && span > 0
            ? (int)Math.Ceiling(span / (2 * iqr / Math.Cbrt(values.Count)))
            : (int)Math.Ceiling(1 + Math.Log2(values.Count));
        return Math.Clamp(suggestion, 1, 60);
    }
}
