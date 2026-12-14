using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class SchellingSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SchellingSubcommand(), args);

    [Fact]
    public void ItDrawsTheGridAndReportsTheSorting()
    {
        var (code, output, _) = Run("--size", "20", "--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(21, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("rounds at tolerance 0.4: 100% content; like neighbours 50% -> 85%", output);
    }

    [Fact]
    public void NoToleranceMeansNoMoves() => Assert.Contains("0 rounds at tolerance 0: 100% content; like neighbours 48% -> 48%", Run("--seed", "2", "--tolerance", "0").Out);

    [Fact]
    public void ZeroRoundsLeavesTheGridMixed() => Assert.Contains("like neighbours 50% -> 50%", Run("--seed", "1", "--size", "20", "--rounds", "0").Out);

    [Fact]
    public void TheSameSeedGivesTheSameDrawing() => Assert.Equal(Run("--seed", "5").Out, Run("--seed", "5").Out);

    [Theory]
    [InlineData("--size", "4")]
    [InlineData("--vacancy", "0.95")]
    [InlineData("--tolerance", "1.5")]
    [InlineData("--rounds", "-1")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
