using System.Globalization;

namespace Halcyon.Domain.Calculation.Signals;

/// <summary>The autocorrelation of a series: how strongly it resembles itself shifted by each lag. A repeating series correlates strongly with itself shifted by its period, so the first peak reveals the period.</summary>
internal sealed class Autocorrelation
{
    /// <summary>The fewest values.</summary>
    public const int LeastValues = 4;

    /// <summary>The most values (the cost is values × lags).</summary>
    public const int MostValues = 20_000;

    /// <summary>The smallest peak that counts as a period.</summary>
    public const double PeakThreshold = 0.2;

    private Autocorrelation(IReadOnlyList<double> coefficients) => Coefficients = coefficients;

    /// <summary>Gets the correlation at each lag from 0 (always 1) upwards, each from -1 to 1.</summary>
    public IReadOnlyList<double> Coefficients { get; }

    /// <summary>Gets the lag of the first clear peak after the correlation has first dropped below zero, which is the series' period in samples, or <see langword="null" /> if there is none (noise, or a trend).</summary>
    public int? Period
    {
        get
        {
            var drop = Enumerable.Range(1, Coefficients.Count - 1).FirstOrDefault(lag => Coefficients[lag] < 0);
            if (drop == 0)
            {
                return null;
            }

            for (var lag = drop + 1; lag < Coefficients.Count - 1; lag++)
            {
                if (Coefficients[lag] >= PeakThreshold && Coefficients[lag] >= Coefficients[lag - 1] && Coefficients[lag] > Coefficients[lag + 1])
                {
                    return lag;
                }
            }

            return null;
        }
    }

    /// <summary>Computes the autocorrelation.</summary>
    /// <param name="values">The series, <see cref="LeastValues" /> to <see cref="MostValues" /> values.</param>
    /// <param name="maxLag">The largest lag to compute, 1 up to one less than half the series length.</param>
    /// <returns>The autocorrelation.</returns>
    /// <exception cref="ArgumentException">The series is too short or too long.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The lag is out of range.</exception>
    /// <exception cref="InvalidOperationException">The series is constant, so it has no variation to correlate.</exception>
    public static Autocorrelation Of(IReadOnlyList<double> values, int maxLag)
    {
        if (values.Count is < LeastValues or > MostValues)
        {
            throw new ArgumentException($"Autocorrelation needs {LeastValues} to {MostValues} values, not {values.Count}.");
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(maxLag, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxLag, values.Count - 1);
        var mean = values.Average();
        var centred = values.Select(v => v - mean).ToArray();
        var variance = centred.Sum(v => v * v);
        if (variance < 1e-300)
        {
            throw new InvalidOperationException("The series is constant, so it has no pattern to correlate.");
        }

        return new Autocorrelation([.. Enumerable.Range(0, maxLag + 1).Select(lag => Enumerable.Range(0, centred.Length - lag).Sum(i => centred[i] * centred[i + lag]) / variance)]);
    }

    /// <summary>Draws the correlation at each lag as a bar that grows right for positive and is marked left for negative values.</summary>
    /// <param name="half">The width of each half of the chart.</param>
    /// <returns>One line per lag: the lag, the coefficient and the bar.</returns>
    public IReadOnlyList<string> Chart(int half = 20)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(half, 1);
        return [.. Coefficients.Select((r, lag) =>
        {
            var length = (int)Math.Round(Math.Abs(r) * half);
            var bar = r >= 0 ? new string(' ', half) + "|" + new string('#', length) : new string(' ', half - length) + new string('-', length) + "|";
            return $"{lag,4} {r.ToString("0.000", CultureInfo.InvariantCulture),7} {bar.TrimEnd()}";
        })];
    }
}
