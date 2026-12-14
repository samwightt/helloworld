using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class AntSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new AntSubcommand(), args);

    [Fact]
    public void ItDrawsTheGridAndSummarisesTheRun()
    {
        var (code, output, _) = Run("--width", "20", "--height", "10", "--steps", "4");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(11, output.TrimEnd().Split(Environment.NewLine).Length);
        Assert.Contains("rule RL, 4 steps; cells by colour 0: 196, 1: 4", output);
        Assert.Contains('@', output);
    }

    [Fact]
    public void AnyRuleCanBeGivenInAnyCase() => Assert.Contains("rule LLRR, 100 steps; cells by colour 0:", Run("--rule", "llrr", "--steps", "100").Out);

    [Fact]
    public void CustomGlyphsAreUsed() => Assert.Contains('#', Run("--steps", "50", "--glyphs", ".#").Out);

    [Fact]
    public void ZeroStepsLeavesAnEmptyGrid() => Assert.Contains("1: 0", Run("--steps", "0").Out);

    [Theory]
    [InlineData("--rule", "RX")]
    [InlineData("--rule", "")]
    [InlineData("--glyphs", " ")]
    [InlineData("--width", "4")]
    [InlineData("--steps", "5000001")]
    [InlineData("--steps", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
