using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--time-cycle</c>: a comma-separated list of parts of the day (<c>morning</c>) or hours (<c>2pm</c>) handed out to the people greeted in turn.</summary>
internal static class DayPartCycle
{
    /// <summary>Reads the list and turns each part of the day into the salutation it stands for.</summary>
    /// <param name="text">What the user typed, such as <c>morning,2pm,night</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="cycle">The salutations, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every entry is a known part of the day or a valid hour.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<Salutation> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        cycle = [];
        problem = null;
        if (!NameList.TrySplit(text, out var times))
        {
            problem = $"{CommandLine.TimeCycleOption} has an empty time in its list.";
            return false;
        }

        var read = new List<Salutation>();
        foreach (var time in times)
        {
            var part = DayParts.TryParseHour(time, out var hour) ? DayParts.At(hour) : time;
            if (!DayParts.TryFind(part, out var words))
            {
                problem = $"Unknown time '{time}'. Choose one of: {string.Join(", ", DayParts.Names)}, or an hour such as 9 or 2pm.";
                return false;
            }

            read.Add(new Salutation(recase(words)));
        }

        cycle = read;
        return true;
    }
}
