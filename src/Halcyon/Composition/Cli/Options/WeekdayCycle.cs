using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--on-cycle</c>: a comma-separated list of days of the week (names or dates) handed out to the people greeted in turn.</summary>
internal static class WeekdayCycle
{
    /// <summary>Reads the list and turns each day into the salutation it stands for.</summary>
    /// <param name="text">What the user typed, such as <c>monday,friday,2026-12-25</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="cycle">The salutations, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every day is a day name or a valid date.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<Salutation> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        cycle = [];
        problem = null;
        if (!NameList.TrySplit(text, out var days))
        {
            problem = $"{CommandLine.OnCycleOption} has an empty day in its list.";
            return false;
        }

        var read = new List<Salutation>();
        foreach (var day in days)
        {
            if (!Weekdays.TryFind(day, out var words))
            {
                problem = $"Unknown day '{day}'. Choose one of: {string.Join(", ", Weekdays.Names)}, or a date such as 2026-12-25.";
                return false;
            }

            read.Add(new Salutation(recase(words)));
        }

        cycle = read;
        return true;
    }
}
