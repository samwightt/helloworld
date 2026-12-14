namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>How an outlier is recognised.</summary>
internal enum OutlierMethod
{
    /// <summary>Tukey's fences: beyond the quartiles by a multiple of the interquartile range.</summary>
    Tukey,

    /// <summary>Further than a number of standard deviations from the mean.</summary>
    ZScore,

    /// <summary>The modified z-score, built on the median and the median absolute deviation, which outliers themselves cannot distort.</summary>
    Mad,
}

/// <summary>A value flagged as an outlier.</summary>
/// <param name="Index">Its position in the series, from 0.</param>
/// <param name="Value">The value.</param>
/// <param name="Score">How extreme it is, in the units of the method's threshold: the distance beyond the nearer fence in interquartile ranges for Tukey (positive above, negative below), otherwise the signed z-score.</param>
internal sealed record Outlier(int Index, double Value, double Score);

/// <summary>Finds the values of a series that sit far from the rest.</summary>
internal static class OutlierDetector
{
    /// <summary>The fewest values.</summary>
    public const int LeastValues = 4;

    /// <summary>Gets the usual threshold for a method.</summary>
    /// <param name="method">The method.</param>
    /// <returns>1.5 for Tukey, 3 for z-score and 3.5 for MAD.</returns>
    public static double DefaultThreshold(OutlierMethod method) => method switch
    {
        OutlierMethod.Tukey => 1.5,
        OutlierMethod.ZScore => 3,
        _ => 3.5,
    };

    /// <summary>Finds the outliers.</summary>
    /// <param name="values">The series, at least <see cref="LeastValues" /> values.</param>
    /// <param name="method">How to recognise them.</param>
    /// <param name="threshold">The method's cut-off, positive: the fence multiple for Tukey, the score size otherwise.</param>
    /// <returns>The outliers in series order.</returns>
    /// <exception cref="ArgumentException">The series is too short or the threshold is not positive.</exception>
    public static IReadOnlyList<Outlier> Find(IReadOnlyList<double> values, OutlierMethod method, double threshold)
    {
        if (values.Count < LeastValues)
        {
            throw new ArgumentException($"Give at least {LeastValues} values to look for outliers.");
        }

        if (threshold <= 0 || double.IsNaN(threshold))
        {
            throw new ArgumentException("The threshold must be positive.");
        }

        return method == OutlierMethod.Tukey ? Fences(values, threshold) : Scores(values, method, threshold);
    }

    /// <summary>Computes a quantile by linear interpolation between the closest ranks.</summary>
    /// <param name="sorted">The values in ascending order.</param>
    /// <param name="fraction">The quantile, from 0 to 1.</param>
    /// <returns>The quantile.</returns>
    public static double Quantile(IReadOnlyList<double> sorted, double fraction)
    {
        var position = fraction * (sorted.Count - 1);
        var below = (int)Math.Floor(position);
        var above = Math.Min(below + 1, sorted.Count - 1);
        return sorted[below] + ((position - below) * (sorted[above] - sorted[below]));
    }

    private static List<Outlier> Fences(IReadOnlyList<double> values, double k)
    {
        var sorted = values.Order().ToList();
        var q1 = Quantile(sorted, 0.25);
        var q3 = Quantile(sorted, 0.75);
        var range = q3 - q1;
        var low = q1 - (k * range);
        var high = q3 + (k * range);
        var found = new List<Outlier>();
        for (var i = 0; i < values.Count; i++)
        {
            if (values[i] < low || values[i] > high)
            {
                var beyond = values[i] < low ? low - values[i] : values[i] - high;
                var score = range == 0 ? double.PositiveInfinity : beyond / range;
                found.Add(new Outlier(i, values[i], values[i] < low ? -score : score));
            }
        }

        return found;
    }

    private static List<Outlier> Scores(IReadOnlyList<double> values, OutlierMethod method, double threshold)
    {
        double centre, spread;
        if (method == OutlierMethod.ZScore)
        {
            centre = values.Average();
            spread = Math.Sqrt(values.Sum(v => (v - centre) * (v - centre)) / (values.Count - 1));
        }
        else
        {
            var sorted = values.Order().ToList();
            centre = Quantile(sorted, 0.5);
            var deviations = values.Select(v => Math.Abs(v - centre)).Order().ToList();
            spread = Quantile(deviations, 0.5) / 0.6745;
        }

        var found = new List<Outlier>();
        for (var i = 0; i < values.Count; i++)
        {
            var distance = values[i] - centre;
            var score = spread == 0 ? (distance == 0 ? 0 : Math.CopySign(double.PositiveInfinity, distance)) : distance / spread;
            if (Math.Abs(score) > threshold)
            {
                found.Add(new Outlier(i, values[i], score));
            }
        }

        return found;
    }
}
