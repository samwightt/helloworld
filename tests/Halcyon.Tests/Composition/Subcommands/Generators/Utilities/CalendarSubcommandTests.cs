using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Utilities;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Utilities;

public class CalendarSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new CalendarSubcommand(), args);

    [Fact]
    public void ItDrawsAMonthWithMarks()
    {
        var lines = Run("2024", "2", "--mark", "14,29").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("   February 2024", lines[0]);
        Assert.Contains("11 12 13 14*15 16 17", lines);
        Assert.Equal("25 26 27 28 29*", lines[^1]);
    }

    [Fact]
    public void MondayStartChangesTheHeader() => Assert.Contains("Mo Tu We Th Fr Sa Su", Run("2026", "12", "--monday").Out);

    [Fact]
    public void AYearAloneDrawsAllTwelveMonths() => Assert.Equal(12, Run("2025").Out.Split(Environment.NewLine).Count(line => line.Contains(" 2025")));

    [Fact]
    public void NoArgumentsDrawsThisMonth() => Assert.Contains(DateTime.Today.Year.ToString(), Run().Out);

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("2024", "13")]
    [InlineData("2024", "1", "2")]
    [InlineData("2024", "1", "--mark", "32")]
    [InlineData("2024", "1", "--mark", "x")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
