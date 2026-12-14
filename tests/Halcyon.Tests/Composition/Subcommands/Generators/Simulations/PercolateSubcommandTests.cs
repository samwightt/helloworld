using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class PercolateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PercolateSubcommand(), args);

    [Fact]
    public void ItDrawsTheGridAndSaysWhetherWaterGetsThrough()
    {
        var (code, output, _) = Run("--size", "20", "--p", "0.62", "--seed", "3");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(21, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("p = 0.62 (critical 0.592746): water gets through; 60% of cells wet", output);
    }

    [Fact]
    public void ABlockedGridSaysSo() => Assert.Contains("water is blocked; 0% of cells wet", Run("--p", "0", "--size", "10").Out);

    [Fact]
    public void TrialsEstimateTheCrossingChance()
    {
        var output = Run("--p", "0.7", "--size", "40", "--trials", "100", "--seed", "1").Out;

        Assert.Contains("40x40 grids at p = 0.7: water got through in 100% of 100 trials", output);
        Assert.Single(output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "4").Out, Run("--seed", "4").Out);

    [Theory]
    [InlineData("--size", "3")]
    [InlineData("--p", "1.5")]
    [InlineData("--p", "x")]
    [InlineData("--trials", "-1")]
    [InlineData("--trials", "10001")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
