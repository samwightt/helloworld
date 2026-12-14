using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class BootstrapSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new BootstrapSubcommand(), args, input);

    private const string Sample = "4.1 5.2 6.3 5.5 4.8 5.9 6.1 5.0 4.4 5.7";

    [Fact]
    public void ItReportsTheEstimate()
    {
        var (code, output, _) = Run(Sample, "--seed", "1");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("observed 5.3", lines[0]);
        Assert.StartsWith("95% interval ", lines[1]);
        Assert.EndsWith("from 5000 resamples", lines[2]);
    }

    [Fact]
    public void ASeedRepeats() => Assert.Equal(Run(Sample, "--seed", "3").Out, Run(Sample, "--seed", "3").Out);

    [Fact]
    public void ChartAddsAHistogram() => Assert.True(Run(Sample, "--seed", "1", "--chart").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length >= 13);

    [Fact]
    public void TheStatisticCanBeChosen() => Assert.StartsWith("observed 5.35", Run(Sample, "--stat", "median").Out);

    [Theory]
    [InlineData("1 2")]
    [InlineData("1 2 x")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--stat", "mode")]
    [InlineData("--resamples", "5")]
    [InlineData("--level", "1")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Sample, option, value).Code);
}
