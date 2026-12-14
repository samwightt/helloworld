using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class DensitySubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new DensitySubcommand(), args, input);

    private const string Points = "0 0\n0.5 0\n0 0.5\n0.5 0.5\n10 10\n10.5 10\n10 10.5\n10.5 10.5\n40 40\n";

    [Fact]
    public void ItReportsClustersAndNoise()
    {
        var (code, output, _) = Run(Points, "--radius", "1", "--min", "3");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("1: 4 points around (0.25, 0.25)", output);
        Assert.Contains("2: 4 points around (10.25, 10.25)", output);
        Assert.EndsWith(". : 1 noise point" + Environment.NewLine, output);
    }

    [Fact]
    public void ALargeRadiusMergesEverything() => Assert.Contains("1: 9 points", Run(Points, "--radius", "100", "--min", "3").Out);

    [Fact]
    public void TheRadiusIsRequired() => Assert.Equal(ExitCode.Of(2), Run(Points).Code);

    [Theory]
    [InlineData("--radius", "0")]
    [InlineData("--radius", "x")]
    [InlineData("--min", "0")]
    [InlineData("--width", "1")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run(Points, "--radius", "1", option, value).Code);

    [Theory]
    [InlineData("")]
    [InlineData("1 x")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input, "--radius", "1").Code);
}
