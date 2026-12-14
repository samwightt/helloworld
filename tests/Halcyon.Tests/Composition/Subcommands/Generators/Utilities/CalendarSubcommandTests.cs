using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Utilities;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Utilities;

public class CalendarSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new CalendarSubcommand(), args, now: () => new DateTime(2024, 9, 15));

    [Fact]
    public void ItDrawsTheNamedMonth()
    {
        var (code, output, _) = Run("2024-03");

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("     March 2024\nMo Tu We Th Fr Sa Su\n", output);
    }

    [Fact]
    public void WithoutAMonthItUsesTheClock() => Assert.StartsWith("   September 2024\n", Run().Out);

    [Fact]
    public void WeekStartChangesTheFirstColumn()
    {
        Assert.Contains("Su Mo Tu", Run("2024-03", "--week-start", "Sunday").Out);
        Assert.Contains("Mo Tu We", Run("2024-03", "--week-start", "monday").Out);
    }

    [Fact]
    public void MarkMarksEveryGivenDay()
    {
        var output = Run("2024-03", "--mark", "5", "--mark", "6").Out;

        Assert.Contains(" 5* 6*", output);
    }

    [Theory]
    [InlineData("2024-13")]
    [InlineData("March")]
    [InlineData("2024-03 2024-04")]
    [InlineData("2024-03 --week-start friday")]
    [InlineData("2024-02 --mark 30")]
    [InlineData("2024-02 --mark x")]
    [InlineData("2024-02 --mark -1")]
    [InlineData("2024-02 --mark")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon calendar", error);
    }
}
