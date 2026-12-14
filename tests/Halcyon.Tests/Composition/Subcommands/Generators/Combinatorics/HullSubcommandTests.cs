using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class HullSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new HullSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItReportsCornersAreaAndPerimeter() =>
        Assert.Equal(
            ["hull 0:0 4:0 4:4 0:4 (4 corners)", "area 16, perimeter 16"],
            Lines(Run("0:0", "4:0", "4:4", "0:4", "2:2").Out));

    [Fact]
    public void PlotDrawsTheGridBelowTheNumbers() =>
        Assert.Equal(["H...H", "..*..", "H...H"], Lines(Run("0:0", "4:0", "4:2", "0:2", "2:1", "--plot").Out).Skip(2));

    [Fact]
    public void NegativeCoordinatesWorkAfterDoubleDash() =>
        Assert.Contains("hull -3:4 0:0 3:4 (3 corners)", Run("--", "0:0", "-3:4", "3:4").Out);

    [Fact]
    public void ASinglePointIsOneCorner() => Assert.Contains("(1 corner)", Run("5:5").Out);

    [Theory]
    [InlineData]
    [InlineData("1")]
    [InlineData("a:b")]
    [InlineData("0:0", "500:0", "--plot")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
