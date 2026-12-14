using System.Globalization;

namespace Halcyon.Domain.Calculation.Signals;

/// <summary>What to do to a series of numbers.</summary>
internal enum FilterMethod
{
    /// <summary>Trailing moving average.</summary>
    MovingAverage,

    /// <summary>Trailing moving median, which ignores single spikes.</summary>
    MovingMedian,

    /// <summary>Exponential smoothing.</summary>
    Exponential,

    /// <summary>Differences between neighbours (a discrete derivative).</summary>
    Difference,

    /// <summary>Running total (a discrete integral).</summary>
    CumulativeSum,

    /// <summary>Standard scores: how many standard deviations each value is from the mean.</summary>
    ZScore,

    /// <summary>Rescaling so the smallest value is 0 and the largest 1.</summary>
    MinMax,
}

/// <summary>Reads and transforms series of numbers: smoothing, differencing, accumulating and rescaling, to tidy data before it reaches <c>spectrum</c>, <c>fit</c> or <c>plot</c>.</summary>
internal static class SeriesFilter
{
    /// <summary>The most numbers in a series.</summary>
    public const int MostValues = 100_000;

    /// <summary>The widest moving window.</summary>
    public const int MostWindow = 1001;

    /// <summary>Reads numbers separated by whitespace or commas.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The numbers.</returns>
    /// <exception cref="FormatException">A token is not a finite number.</exception>
    /// <exception cref="ArgumentException">There are no numbers, or more than <see cref="MostValues" />.</exception>
    public static IReadOnlyList<double> Parse(string text)
    {
        var values = new List<double>();
        foreach (var token in text.Split([' ', '\t', '\r', '\n', ','], StringSplitOptions.RemoveEmptyEntries))
        {
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
            {
                throw new FormatException($"'{token}' is not a number.");
            }

            values.Add(value);
        }

        if (values.Count is 0 or > MostValues)
        {
            throw new ArgumentException($"Give 1 to {MostValues} numbers, not {values.Count}.");
        }

        return values;
    }

    /// <summary>Applies a filter.</summary>
    /// <param name="values">The series.</param>
    /// <param name="method">What to do.</param>
    /// <param name="window">The window of the moving filters, 1 to <see cref="MostWindow" />; the first values use the shorter window available.</param>
    /// <param name="alpha">The weight of the newest value in exponential smoothing, above 0 and at most 1.</param>
    /// <returns>The filtered series: the same length, except <see cref="FilterMethod.Difference" /> which is one shorter.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The window or alpha is out of range.</exception>
    /// <exception cref="ArgumentException">The series is too short for the method.</exception>
    public static IReadOnlyList<double> Apply(IReadOnlyList<double> values, FilterMethod method, int window = 5, double alpha = 0.3)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(window, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(window, MostWindow);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(alpha, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(alpha, 1);
        if (values.Count == 0 || (method == FilterMethod.Difference && values.Count < 2))
        {
            throw new ArgumentException("The series is too short for that filter.");
        }

        return method switch
        {
            FilterMethod.MovingAverage => [.. Enumerable.Range(0, values.Count).Select(i => Trailing(values, i, window).Average())],
            FilterMethod.MovingMedian => [.. Enumerable.Range(0, values.Count).Select(i => Median(Trailing(values, i, window)))],
            FilterMethod.Exponential => Exponential(values, alpha),
            FilterMethod.Difference => [.. Enumerable.Range(1, values.Count - 1).Select(i => values[i] - values[i - 1])],
            FilterMethod.CumulativeSum => Cumulative(values),
            FilterMethod.ZScore => ZScores(values),
            _ => MinMax(values),
        };
    }

    private static double[] Trailing(IReadOnlyList<double> values, int index, int window) => [.. values.Skip(Math.Max(0, index - window + 1)).Take(Math.Min(window, index + 1))];

    private static double Median(double[] values)
    {
        var sorted = values.Order().ToArray();
        return sorted.Length % 2 == 1 ? sorted[sorted.Length / 2] : (sorted[sorted.Length / 2 - 1] + sorted[sorted.Length / 2]) / 2;
    }

    private static List<double> Exponential(IReadOnlyList<double> values, double alpha)
    {
        var result = new List<double> { values[0] };
        for (var i = 1; i < values.Count; i++)
        {
            result.Add(alpha * values[i] + (1 - alpha) * result[i - 1]);
        }

        return result;
    }

    private static List<double> Cumulative(IReadOnlyList<double> values)
    {
        var total = 0.0;
        return [.. values.Select(value => total += value)];
    }

    private static List<double> ZScores(IReadOnlyList<double> values)
    {
        var mean = values.Average();
        var deviation = Math.Sqrt(values.Average(value => (value - mean) * (value - mean)));
        return [.. values.Select(value => deviation == 0 ? 0 : (value - mean) / deviation)];
    }

    private static List<double> MinMax(IReadOnlyList<double> values)
    {
        double low = values.Min(), high = values.Max();
        return [.. values.Select(value => high == low ? 0 : (value - low) / (high - low))];
    }
}
