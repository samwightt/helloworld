namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One correlation coefficient with its significance.</summary>
/// <param name="Coefficient">The coefficient, from -1 to 1.</param>
/// <param name="PValue">The two-sided p-value: the chance of a correlation this strong if the variables were unrelated.</param>
internal sealed record CorrelationCoefficient(double Coefficient, double PValue);

/// <summary>The relationship between two paired variables.</summary>
/// <param name="Count">How many pairs.</param>
/// <param name="Pearson">The linear (Pearson) correlation.</param>
/// <param name="Spearman">The rank (Spearman) correlation, which also catches monotonic curves and resists outliers.</param>
/// <param name="Low">The low end of the 95% interval of the Pearson coefficient, or <see langword="null" /> with fewer than 4 pairs or a perfect correlation.</param>
/// <param name="High">The high end of that interval, or <see langword="null" />.</param>
internal sealed record CorrelationResult(int Count, CorrelationCoefficient Pearson, CorrelationCoefficient Spearman, double? Low, double? High);

/// <summary>Measures how strongly two paired variables move together.</summary>
internal static class Correlation
{
    /// <summary>The fewest pairs.</summary>
    public const int LeastPairs = 3;

    /// <summary>Correlates the pairs.</summary>
    /// <param name="points">The (x, y) pairs, at least <see cref="LeastPairs" />.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">There are too few pairs, or one variable never changes.</exception>
    public static CorrelationResult Of(IReadOnlyList<(double X, double Y)> points)
    {
        if (points.Count < LeastPairs)
        {
            throw new ArgumentException($"Give at least {LeastPairs} pairs to correlate.");
        }

        var xs = points.Select(p => p.X).ToArray();
        var ys = points.Select(p => p.Y).ToArray();
        if (xs.Distinct().Count() < 2 || ys.Distinct().Count() < 2)
        {
            throw new ArgumentException("A variable that never changes cannot be correlated.");
        }

        var pearson = Pearson(xs, ys);
        var spearman = Pearson(Ranks(xs), Ranks(ys));
        double? low = null;
        double? high = null;
        if (points.Count >= 4 && Math.Abs(pearson) < 1)
        {
            var z = Math.Atanh(pearson);
            var margin = Distributions.NormalQuantile(0.975) / Math.Sqrt(points.Count - 3);
            low = Math.Tanh(z - margin);
            high = Math.Tanh(z + margin);
        }

        return new CorrelationResult(points.Count, With(pearson, points.Count), With(spearman, points.Count), low, high);
    }

    /// <summary>Names the strength of a coefficient with the usual rule-of-thumb bands.</summary>
    /// <param name="coefficient">A coefficient from -1 to 1.</param>
    /// <returns>For example <c>strong positive</c>, or <c>none</c> below 0.1 in size.</returns>
    public static string Strength(double coefficient)
    {
        var size = Math.Abs(coefficient);
        var band = size switch
        {
            < 0.1 => null,
            < 0.3 => "weak",
            < 0.5 => "moderate",
            < 0.8 => "strong",
            _ => "very strong",
        };
        return band is null ? "none" : $"{band} {(coefficient > 0 ? "positive" : "negative")}";
    }

    /// <summary>Replaces values by their ranks, from 1, giving tied values the average of the ranks they share.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The ranks, in the order of the values.</returns>
    public static double[] Ranks(IReadOnlyList<double> values)
    {
        var order = Enumerable.Range(0, values.Count).OrderBy(i => values[i]).ToArray();
        var ranks = new double[values.Count];
        for (var start = 0; start < order.Length;)
        {
            var end = start;
            while (end + 1 < order.Length && values[order[end + 1]] == values[order[start]])
            {
                end++;
            }

            for (var i = start; i <= end; i++)
            {
                ranks[order[i]] = ((start + end) / 2.0) + 1;
            }

            start = end + 1;
        }

        return ranks;
    }

    private static CorrelationCoefficient With(double r, int count)
    {
        if (Math.Abs(r) >= 1)
        {
            return new CorrelationCoefficient(Math.Sign(r), 0);
        }

        var t = r * Math.Sqrt((count - 2) / (1 - (r * r)));
        return new CorrelationCoefficient(r, TestDistributions.StudentTwoSided(t, count - 2));
    }

    private static double Pearson(double[] xs, double[] ys)
    {
        var mx = xs.Average();
        var my = ys.Average();
        double sxy = 0, sxx = 0, syy = 0;
        for (var i = 0; i < xs.Length; i++)
        {
            sxy += (xs[i] - mx) * (ys[i] - my);
            sxx += (xs[i] - mx) * (xs[i] - mx);
            syy += (ys[i] - my) * (ys[i] - my);
        }

        var r = sxy / Math.Sqrt(sxx * syy);
        return Math.Clamp(r, -1, 1);
    }
}
