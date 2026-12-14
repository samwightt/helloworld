using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Schedules;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary>
/// <c>halcyon cron</c>: lists the next times a five-field cron schedule fires, one per line, starting from now or from a chosen moment.
/// </summary>
internal sealed class CronSubcommand : ISubcommand
{
    private const string Count = "--count";
    private const string From = "--from";
    private const string MomentFormat = "yyyy-MM-dd HH:mm";

    /// <inheritdoc />
    public string Name => "cron";

    /// <inheritdoc />
    public string Summary => "List the next times a cron schedule fires.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon cron \"<minute hour day-of-month month day-of-week>\" [{Count} <n>] [{From} \"{MomentFormat}\"]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, From], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the schedule as one quoted argument, such as \"*/15 9-17 * * 1-5\".");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, 1000, 5, out var count, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var start = io.Context.Now();
        if (parsed.TryGet(From, out var fromText)
            && !DateTime.TryParseExact(fromText, MomentFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out start))
        {
            return SubcommandCatalog.Refuse(this, io, $"'{fromText}' is not a moment; write it like 2026-01-31 08:30.");
        }

        CronExpression schedule;
        try
        {
            schedule = CronExpression.Parse(parsed.Positionals[0]);
        }
        catch (FormatException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        foreach (var moment in schedule.Next(start, count))
        {
            io.Out.WriteLine($"{moment.ToString(MomentFormat, CultureInfo.InvariantCulture)} {moment.DayOfWeek.ToString()[..3]}");
        }

        return ExitCode.Success;
    }
}
