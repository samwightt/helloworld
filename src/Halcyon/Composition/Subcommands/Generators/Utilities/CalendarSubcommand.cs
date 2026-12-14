using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary><c>halcyon calendar</c>: draws a month or a whole year, with optional starred days.</summary>
internal sealed class CalendarSubcommand : ISubcommand
{
    private const string Monday = "--monday";
    private const string Mark = "--mark";

    /// <inheritdoc />
    public string Name => "calendar";

    /// <inheritdoc />
    public string Summary => "Draw a month or a year as a calendar, with chosen days starred.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon calendar [<year> [<month>]] [{Monday}] [{Mark} <days>]   (days are comma separated, e.g. 1,15,31; no year means this month)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Mark], [Monday], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give at most a year and a month.");
        }

        var today = DateTime.Today;
        if (!TryNumber(parsed.Positionals, 0, "year", MonthCalendar.LeastYear, MonthCalendar.MostYear, today.Year, out var year, out problem)
            || !TryNumber(parsed.Positionals, 1, "month", 1, 12, today.Month, out var month, out problem)
            || !TryMarks(parsed, out var marked, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var start = parsed.Has(Monday) ? DayOfWeek.Monday : DayOfWeek.Sunday;
        var wholeYear = parsed.Positionals.Count == 1;
        foreach (var line in wholeYear ? MonthCalendar.Year(year, start, marked) : MonthCalendar.Month(year, month, start, marked))
        {
            io.Out.WriteLine(line.TrimEnd());
        }

        return ExitCode.Success;
    }

    private static bool TryNumber(IReadOnlyList<string> given, int index, string what, int least, int most, int fallback, out int number, out string? problem)
    {
        number = fallback;
        problem = null;
        if (index >= given.Count)
        {
            return true;
        }

        if (int.TryParse(given[index], NumberStyles.None, CultureInfo.InvariantCulture, out number) && number >= least && number <= most)
        {
            return true;
        }

        problem = $"The {what} must be a whole number from {least} to {most}, not '{given[index]}'.";
        return false;
    }

    private static bool TryMarks(SubcommandArguments parsed, out HashSet<int> marked, out string? problem)
    {
        marked = [];
        problem = null;
        if (!parsed.TryGet(Mark, out var text))
        {
            return true;
        }

        foreach (var part in text.Split(',', StringSplitOptions.TrimEntries))
        {
            if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var day) || day is < 1 or > 31)
            {
                problem = $"{Mark} needs days from 1 to 31 separated by commas, not '{part}'.";
                return false;
            }

            marked.Add(day);
        }

        return true;
    }
}
