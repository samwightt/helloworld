using System.Globalization;

namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One step of a Kaplan–Meier survival curve, at a time at which at least one event happened.</summary>
/// <param name="Time">The time of the step.</param>
/// <param name="AtRisk">How many subjects were still being followed just before it.</param>
/// <param name="Events">How many events (deaths, failures) happened at it.</param>
/// <param name="Survival">The estimated chance of surviving beyond it, from 0 to 1.</param>
/// <param name="Low">The low end of the 95% confidence interval of the survival (Greenwood, log-log transformed).</param>
/// <param name="High">The high end of that interval.</param>
internal sealed record SurvivalStep(double Time, int AtRisk, int Events, double Survival, double Low, double High);

/// <summary>The Kaplan–Meier estimator of a survival curve from observations that may be censored: subjects that left the study without the event having happened to them.</summary>
internal static class KaplanMeier
{
    /// <summary>The most observations.</summary>
    public const int MostObservations = 100_000;

    /// <summary>Reads observations, one per line, as <c>time</c> or <c>time event</c>, where event is 1 (it happened, the default) or 0 (censored). Commas and blank or <c>#</c> lines are ignored.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The (time, happened) pairs.</returns>
    /// <exception cref="FormatException">A line is not a time and an optional 0 or 1.</exception>
    /// <exception cref="ArgumentException">There are no observations or too many.</exception>
    public static IReadOnlyList<(double Time, bool Event)> Parse(string text)
    {
        var observations = new List<(double, bool)>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#')
            {
                continue;
            }

            var parts = line.Split([' ', '\t', ','], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length is < 1 or > 2
                || !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var time)
                || !double.IsFinite(time) || time < 0
                || (parts.Length == 2 && parts[1] is not ("0" or "1")))
            {
                throw new FormatException($"'{line}' is not a time (zero or more) with an optional 0 (censored) or 1 (event).");
            }

            observations.Add((time, parts.Length == 1 || parts[1] == "1"));
        }

        if (observations.Count is 0 or > MostObservations)
        {
            throw new ArgumentException($"Give 1 to {MostObservations} observations, not {observations.Count}.");
        }

        return observations;
    }

    /// <summary>Estimates the survival curve.</summary>
    /// <param name="observations">The (time, happened) pairs.</param>
    /// <returns>One step per distinct time at which an event happened, in time order; empty if no event happened.</returns>
    public static IReadOnlyList<SurvivalStep> Estimate(IReadOnlyList<(double Time, bool Event)> observations)
    {
        var steps = new List<SurvivalStep>();
        var atRisk = observations.Count;
        var survival = 1.0;
        var greenwood = 0.0;
        foreach (var group in observations.GroupBy(o => o.Time).OrderBy(g => g.Key))
        {
            var events = group.Count(o => o.Event);
            if (events > 0)
            {
                survival *= 1.0 - (double)events / atRisk;
                greenwood += atRisk > events ? (double)events / ((double)atRisk * (atRisk - events)) : 0;
                var (low, high) = Interval(survival, greenwood);
                steps.Add(new SurvivalStep(group.Key, atRisk, events, survival, low, high));
            }

            atRisk -= group.Count();
        }

        return steps;
    }

    /// <summary>Finds the median survival time: the first time the curve drops to one half or below.</summary>
    /// <param name="steps">The curve from <see cref="Estimate" />.</param>
    /// <returns>The time, or <see langword="null" /> if the curve never reaches 0.5.</returns>
    public static double? Median(IReadOnlyList<SurvivalStep> steps) => steps.FirstOrDefault(s => s.Survival <= 0.5)?.Time;

    private static (double Low, double High) Interval(double survival, double greenwood)
    {
        if (survival <= 0 || survival >= 1 || greenwood <= 0)
        {
            return (survival, survival);
        }

        var spread = 1.96 * Math.Sqrt(greenwood) / Math.Abs(Math.Log(survival));
        return (Math.Pow(survival, Math.Exp(spread)), Math.Pow(survival, Math.Exp(-spread)));
    }
}
