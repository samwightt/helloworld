namespace Halcyon.Domain.Calculation.Signals;

/// <summary>The statistic a bootstrap estimates.</summary>
internal enum BootstrapStatistic
{
    /// <summary>The average.</summary>
    Mean,

    /// <summary>The middle value.</summary>
    Median,

    /// <summary>The sample standard deviation.</summary>
    StandardDeviation,
}

/// <summary>A bootstrap estimate: how much a statistic of a sample would vary if the sample were drawn again, learned by resampling the sample itself with replacement.</summary>
internal sealed class BootstrapEstimate
{
    /// <summary>The fewest values.</summary>
    public const int LeastValues = 3;

    /// <summary>The fewest resamples.</summary>
    public const int LeastResamples = 100;

    /// <summary>The most resamples.</summary>
    public const int MostResamples = 200_000;

    private BootstrapEstimate(double observed, IReadOnlyList<double> resampled, double low, double high)
    {
        Observed = observed;
        Resampled = resampled;
        Low = low;
        High = high;
    }

    /// <summary>Gets the statistic of the sample itself.</summary>
    public double Observed { get; }

    /// <summary>Gets the statistic of every resample, in ascending order.</summary>
    public IReadOnlyList<double> Resampled { get; }

    /// <summary>Gets the low end of the percentile confidence interval.</summary>
    public double Low { get; }

    /// <summary>Gets the high end of the percentile confidence interval.</summary>
    public double High { get; }

    /// <summary>Gets the standard error: the standard deviation of the resampled statistic.</summary>
    public double StandardError
    {
        get
        {
            var mean = Resampled.Average();
            return Math.Sqrt(Resampled.Sum(v => (v - mean) * (v - mean)) / (Resampled.Count - 1));
        }
    }

    /// <summary>Resamples a sample.</summary>
    /// <param name="values">The sample, at least <see cref="LeastValues" /> values.</param>
    /// <param name="statistic">The statistic to estimate.</param>
    /// <param name="resamples">How many resamples, from <see cref="LeastResamples" /> to <see cref="MostResamples" />.</param>
    /// <param name="level">The confidence level, above 0 and below 1.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The estimate.</returns>
    /// <exception cref="ArgumentException">An argument is out of range.</exception>
    public static BootstrapEstimate Of(IReadOnlyList<double> values, BootstrapStatistic statistic, int resamples, double level, Random random)
    {
        if (values.Count < LeastValues)
        {
            throw new ArgumentException($"Give at least {LeastValues} values to resample.");
        }

        if (resamples is < LeastResamples or > MostResamples)
        {
            throw new ArgumentException($"Use {LeastResamples} to {MostResamples} resamples.");
        }

        if (level is <= 0 or >= 1)
        {
            throw new ArgumentException("The confidence level must be above 0 and below 1.");
        }

        var buffer = new double[values.Count];
        var results = new double[resamples];
        for (var r = 0; r < resamples; r++)
        {
            for (var i = 0; i < buffer.Length; i++)
            {
                buffer[i] = values[random.Next(values.Count)];
            }

            results[r] = Measure(buffer, statistic);
        }

        Array.Sort(results);
        var tail = (1 - level) / 2;
        return new BootstrapEstimate(Measure(values.ToArray(), statistic), results, OutlierDetector.Quantile(results, tail), OutlierDetector.Quantile(results, 1 - tail));
    }

    /// <summary>Counts the resampled statistics into equal-width bins.</summary>
    /// <param name="bins">How many bins, at least 1.</param>
    /// <returns>For each bin, its low edge and how many resamples fell in it.</returns>
    public IReadOnlyList<(double Edge, int Count)> Histogram(int bins)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(bins, 1);
        var min = Resampled[0];
        var width = (Resampled[^1] - min) / bins;
        var counts = new int[bins];
        foreach (var value in Resampled)
        {
            counts[width == 0 ? 0 : Math.Min(bins - 1, (int)((value - min) / width))]++;
        }

        return counts.Select((count, i) => (min + (i * width), count)).ToList();
    }

    private static double Measure(double[] values, BootstrapStatistic statistic)
    {
        switch (statistic)
        {
            case BootstrapStatistic.Mean:
                return values.Average();
            case BootstrapStatistic.Median:
                return OutlierDetector.Quantile([.. values.Order()], 0.5);
            default:
                var mean = values.Average();
                return Math.Sqrt(values.Sum(v => (v - mean) * (v - mean)) / (values.Length - 1));
        }
    }
}
