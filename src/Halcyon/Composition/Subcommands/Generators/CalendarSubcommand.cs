using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calendars;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon calendar</c>: draws a month (this one unless <c>YYYY-MM</c> is given) as a text calendar, with chosen days marked.
/// </summary>
internal sealed class CalendarSubcommand : ISubcommand
{
    private const string WeekStart = "--week-start";
    private const string Mark = "--mark";

    /// <inheritdoc />
    public string Name => "calendar";

    /// <inheritdoc />
    public string Summary => "Draw a month as a text calendar, with chosen days marked.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon calendar [YYYY-MM] [{WeekStart} monday|sunday] [{Mark} <day>]...";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [WeekStart], [], [Mark], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        var now = io.Context.Now();
        var (year, month) = (now.Year, now.Month);
        if (parsed.Positionals.Count == 1)
        {
            if (!DateTime.TryParseExact(parsed.Positionals[0], "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var named))
            {
                return SubcommandCatalog.Refuse(this, io, $"'{parsed.Positionals[0]}' is not a month; write it like 2024-03.");
            }

            (year, month) = (named.Year, named.Month);
        }

        var firstDay = DayOfWeek.Monday;
        if (parsed.TryGet(WeekStart, out var weekStart))
        {
            switch (weekStart.ToLowerInvariant())
            {
                case "monday":
                    break;
                case "sunday":
                    firstDay = DayOfWeek.Sunday;
                    break;
                default:
                    return SubcommandCatalog.Refuse(this, io, $"Unknown week start '{weekStart}'. Choose one of: monday, sunday.");
            }
        }

        var days = DateTime.DaysInMonth(year, month);
        var marked = new List<int>();
        foreach (var text in parsed.GetAll(Mark))
        {
            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var day) || day < 1 || day > days)
            {
                return SubcommandCatalog.Refuse(this, io, $"{Mark} needs a day from 1 to {days}, not '{text}'.");
            }

            marked.Add(day);
        }

        io.Out.WriteLine(MonthCalendar.Render(year, month, firstDay, marked));
        return ExitCode.Success;
    }
}
