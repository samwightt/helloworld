using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Games;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Games;

public class OddsSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new OddsSubcommand(), args);

    [Fact]
    public void ItChartsEveryTotalWithTheAverage()
    {
        var (code, output, _) = Run("d4", "--width", "10");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("average 2.5, range 1 to 4\n1  25.0% ##########\n2  25.0% ##########\n3  25.0% ##########\n4  25.0% ##########\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void TheTallestBarFillsTheWidth()
    {
        var lines = Run("2d6", "--width", "20").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Contains(lines, line => line.StartsWith(" 7") && line.EndsWith(new string('#', 20)));
    }

    [Fact]
    public void AtLeastShowsCumulativeChances()
    {
        var lines = Run("d4", "--at-least").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.StartsWith(">=1 100.0%", lines[1]);
        Assert.StartsWith(">=4  25.0%", lines[4]);
    }

    [Fact]
    public void EstimatedFiguresAreLabelled() => Assert.Contains("(estimated)", Run("10d20k3").Out);

    [Theory]
    [InlineData]
    [InlineData("2d6", "3d4")]
    [InlineData("nonsense")]
    [InlineData("2d6", "--width", "0")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
