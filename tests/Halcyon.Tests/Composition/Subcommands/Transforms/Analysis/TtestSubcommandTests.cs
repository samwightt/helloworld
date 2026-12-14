using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class TtestSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new TtestSubcommand(), args, input);

    [Fact]
    public void TwoLinesRunWelch()
    {
        var (code, output, _) = Run("1 2 3 4 5\n3 4 5 6 7");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("Welch's t-test", output);
        Assert.Contains("t(8) = -2, p = 0.0805", output);
        Assert.Contains("95% confidence interval", output);
    }

    [Fact]
    public void MuRunsAOneSampleTest()
    {
        var (code, output, _) = Run("1 2 3 4 5", "--mu", "0");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("one-sample t-test against 0", output);
        Assert.Contains("p = 0.0132", output);
    }

    [Fact]
    public void PairedAndPooledChooseTheirTests()
    {
        Assert.Contains("paired t-test", Run("5 6 7 8\n4 4 6 5", "--paired").Out);
        Assert.Contains("equal variances", Run("1 2 3 4 5\n3 4 5 6 7", "--pooled").Out);
    }

    [Fact]
    public void ConfidenceIsReported() => Assert.Contains("90% confidence", Run("1 2 3 4 5", "--mu", "0", "--confidence", "0.9").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 3\n4")]
    [InlineData("a b\nc d")]
    [InlineData("")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ContradictoryOptionsExitTwo()
    {
        Assert.Equal(ExitCode.Of(2), Run("1 2\n3 4", "--paired", "--pooled").Code);
        Assert.Equal(ExitCode.Of(2), Run("1 2\n3 4", "--mu", "1", "--paired").Code);
        Assert.Equal(ExitCode.Of(2), Run("1 2 3", "--mu", "1", "--confidence", "2").Code);
    }
}
