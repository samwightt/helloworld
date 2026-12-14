using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Utilities;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Utilities;

public class CronSubcommandTests
{
    private static readonly DateTime Now = new(2026, 3, 2, 9, 7, 30);

    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new CronSubcommand(), args, now: () => Now);

    [Fact]
    public void ItListsTheNextTimesAfterNow()
    {
        var (code, output, _) = Run("*/20 * * * *", "--count", "3");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["2026-03-02 09:20 Mon", "2026-03-02 09:40 Mon", "2026-03-02 10:00 Mon"], output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')));
    }

    [Fact]
    public void ItListsFiveByDefault() => Assert.Equal(5, Run("* * * * *").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);

    [Fact]
    public void ItStartsFromAGivenMoment() =>
        Assert.Equal("2027-01-01 00:00 Fri", Run("0 0 1 1 *", "--count", "1", "--from", "2026-06-01 12:00").Out.Trim());

    [Fact]
    public void AnImpossibleScheduleSucceedsWithNoOutput()
    {
        var (code, output, _) = Run("0 0 31 2 *");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(string.Empty, output);
    }

    [Theory]
    [InlineData("* * * *")]
    [InlineData("99 * * * *")]
    public void ItRefusesBadSchedules(string schedule)
    {
        var (code, _, error) = Run(schedule);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("halcyon cron", error);
    }

    [Fact]
    public void ItRefusesAMissingSchedule() => Assert.Equal(SubcommandCatalog.UsageError, Run().Code);

    [Fact]
    public void ItRefusesTwoSchedules() => Assert.Equal(SubcommandCatalog.UsageError, Run("* * * * *", "* * * * *").Code);

    [Theory]
    [InlineData("--count", "0")]
    [InlineData("--count", "1001")]
    [InlineData("--from", "yesterday")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run("* * * * *", option, value);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("halcyon cron", error);
    }
}
