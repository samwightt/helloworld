using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class TrendSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new TrendSubcommand(), args, input);

    [Fact]
    public void ItReportsARisingTrend()
    {
        var (code, output, _) = Run("1 2 3 4 5 6 7 8");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("8 values: S = 28, tau = 1,", lines[0]);
        Assert.Equal("Sen's slope: +1 per step", lines[1]);
        Assert.Equal("significant rising trend (alpha 0.05)", lines[2]);
    }

    [Fact]
    public void ItReportsAFallingTrend() => Assert.Contains("significant falling trend", Run("9 8 7 6 5 4 3 2").Out);

    [Fact]
    public void NoiseHasNoSignificantTrend() => Assert.Contains("no significant trend", Run("5 2 8 3 7 4 6 1 9 5 3 7").Out);

    [Fact]
    public void AStricterAlphaCanRejectAWeakTrend() => Assert.Contains("no significant trend (alpha 0.001)", Run("1 3 2 4 5", "--alpha", "0.001").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 x 4")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("0")]
    [InlineData("0.9")]
    public void BadAlphaExitsTwo(string alpha) => Assert.Equal(ExitCode.Of(2), Run("1 2 3 4 5", "--alpha", alpha).Code);
}
