using Halcyon.Composition.Cli;
using System.Globalization;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options that open the greeting with the words of a part of the day: <c>--time-of-day</c> and <c>--at</c>.</summary>
internal static class DayPartOptions
{
    /// <summary>Reads the day-part options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="words">The opening words of the chosen part of the day, or <see langword="null"/> when neither option was given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the options are valid: a known part of the day, or an hour from 0 to 23, and when both are given the hour wins, so an explicit <c>--at</c> beats a <c>--time-of-day</c> that came from a config file or the environment.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out string? words, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        words = null;
        problem = null;
        var hasPart = values.TryGetValue(CommandLine.TimeOfDayOption, out var dayPart);
        var hasHour = values.TryGetValue(CommandLine.AtOption, out var hourText);
        if (hasPart && !hasHour)
        {
            if (!GreetingDayParts.TryFind(dayPart!, out words))
            {
                problem = $"Unknown time of day '{dayPart}'. Choose one of: {string.Join(", ", GreetingDayParts.Names)}, {GreetingDayParts.AutoMarker}.";
                return false;
            }
        }
        else if (hasHour)
        {
            if (!int.TryParse(hourText, NumberStyles.None, CultureInfo.InvariantCulture, out var hour) || hour > 23)
            {
                problem = $"{CommandLine.AtOption} needs an hour from 0 to 23, not '{hourText}'.";
                return false;
            }

            GreetingDayParts.TryFind(GreetingDayParts.At(hour), out words);
        }

        return true;
    }
}
