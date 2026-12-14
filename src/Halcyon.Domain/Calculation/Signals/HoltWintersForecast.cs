namespace Halcyon.Domain.Calculation.Signals;

/// <summary>A forecast made with Holt–Winters exponential smoothing: a level, a trend and, optionally, a repeating seasonal pattern, each updated as the series is read.</summary>
internal sealed class HoltWintersForecast
{
    /// <summary>The fewest values for a series without a season.</summary>
    public const int LeastValues = 3;

    /// <summary>The most values.</summary>
    public const int MostValues = 20_000;

    /// <summary>The most values to forecast.</summary>
    public const int MostAhead = 1000;

    private const double Step = 0.1;

    private HoltWintersForecast(double alpha, double beta, double? gamma, double rmse, IReadOnlyList<double> values)
    {
        Alpha = alpha;
        Beta = beta;
        Gamma = gamma;
        Rmse = rmse;
        Values = values;
    }

    /// <summary>Gets the level smoothing factor, from 0 to 1.</summary>
    public double Alpha { get; }

    /// <summary>Gets the trend smoothing factor, from 0 to 1.</summary>
    public double Beta { get; }

    /// <summary>Gets the seasonal smoothing factor, or <see langword="null" /> without a season.</summary>
    public double? Gamma { get; }

    /// <summary>Gets the root-mean-square error of the one-step-ahead predictions the factors were judged by.</summary>
    public double Rmse { get; }

    /// <summary>Gets the forecast values, the first being one step past the end of the series.</summary>
    public IReadOnlyList<double> Values { get; }

    /// <summary>Forecasts a series.</summary>
    /// <param name="series">The observed values.</param>
    /// <param name="ahead">How many values to forecast, from 1 to <see cref="MostAhead" />.</param>
    /// <param name="period">The length of the repeating season, or <see langword="null" /> for none; at least 2, and the series must hold two whole seasons.</param>
    /// <param name="alpha">A fixed level factor from 0 (exclusive) to 1, or <see langword="null" /> to search for the best.</param>
    /// <param name="beta">A fixed trend factor, or <see langword="null" /> to search.</param>
    /// <param name="gamma">A fixed seasonal factor, or <see langword="null" /> to search.</param>
    /// <returns>The forecast.</returns>
    /// <exception cref="ArgumentException">The series is too short or too long, or an option is out of range.</exception>
    public static HoltWintersForecast Of(IReadOnlyList<double> series, int ahead, int? period = null, double? alpha = null, double? beta = null, double? gamma = null)
    {
        var least = period is { } p ? 2 * p : LeastValues;
        if (series.Count < least || series.Count > MostValues)
        {
            throw new ArgumentException($"Give {least} to {MostValues} values, not {series.Count}.");
        }

        if (ahead is < 1 or > MostAhead)
        {
            throw new ArgumentException($"Forecast 1 to {MostAhead} values ahead.");
        }

        if (period is < 2)
        {
            throw new ArgumentException("A season needs at least 2 values.");
        }

        foreach (var factor in new[] { alpha, beta, gamma })
        {
            if (factor is <= 0 or > 1)
            {
                throw new ArgumentException("Smoothing factors must be above 0 and at most 1.");
            }
        }

        var seasonLength = period ?? 0;
        var best = (Error: double.PositiveInfinity, A: 0.0, B: 0.0, G: 0.0, State: default(State));
        foreach (var a in Candidates(alpha))
        {
            foreach (var b in Candidates(beta))
            {
                foreach (var g in seasonLength > 0 ? Candidates(gamma) : [0.0])
                {
                    var state = Smooth(series, seasonLength, a, b, g);
                    if (state.Error < best.Error)
                    {
                        best = (state.Error, a, b, g, state);
                    }
                }
            }
        }

        var count = series.Count - Math.Max(seasonLength, 1);
        var values = Enumerable.Range(1, ahead).Select(h => best.State.Level + (h * best.State.Trend) + (seasonLength > 0 ? best.State.Season[(series.Count + h - 1) % seasonLength] : 0)).ToList();
        return new HoltWintersForecast(best.A, best.B, seasonLength > 0 ? best.G : null, Math.Sqrt(best.Error / count), values);
    }

    private static IEnumerable<double> Candidates(double? fixedFactor)
    {
        if (fixedFactor is { } value)
        {
            return [value];
        }

        return Enumerable.Range(1, 9).Select(i => i * Step);
    }

    private static State Smooth(IReadOnlyList<double> x, int m, double a, double b, double g)
    {
        double level, trend;
        var season = new double[Math.Max(m, 1)];
        int from;
        if (m > 0)
        {
            level = x.Take(m).Average();
            trend = (x.Skip(m).Take(m).Average() - level) / m;
            for (var i = 0; i < m; i++)
            {
                season[i] = x[i] - level;
            }

            from = m;
        }
        else
        {
            level = x[0];
            trend = x[1] - x[0];
            from = 1;
        }

        var error = 0.0;
        for (var t = from; t < x.Count; t++)
        {
            var s = m > 0 ? season[t % m] : 0;
            var miss = x[t] - (level + trend + s);
            error += miss * miss;
            var next = (a * (x[t] - s)) + ((1 - a) * (level + trend));
            trend = (b * (next - level)) + ((1 - b) * trend);
            if (m > 0)
            {
                season[t % m] = (g * (x[t] - next)) + ((1 - g) * s);
            }

            level = next;
        }

        return new State(error, level, trend, season);
    }

    private readonly record struct State(double Error, double Level, double Trend, double[] Season);
}
