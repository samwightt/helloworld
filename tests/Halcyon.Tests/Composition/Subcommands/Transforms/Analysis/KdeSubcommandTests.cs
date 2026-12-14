using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class KdeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new KdeSubcommand(), args, input);

    [Fact]
    public void ItDrawsOneBarPerRowAndReportsThePeak()
    {
        var (code, output, _) = Run("1 2 2 3 3 3 4 4 5", "--rows", "10");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(11, lines.Length);
        Assert.Contains("the density peaks near", lines[^1]);
        Assert.Contains("#", lines[0] + lines[5]);
    }

    [Fact]
    public void ABandwidthIsReported() => Assert.Contains("bandwidth 0.5;", Run("1 2 3 4", "--bandwidth", "0.5").Out);

    [Theory]
    [InlineData("1")]
    [InlineData("2 2 2")]
    [InlineData("a b")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--rows", "1")]
    [InlineData("--rows", "501")]
    [InlineData("--bandwidth", "-1")]
    [InlineData("--width", "0")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("1 2 3", option, value).Code);
}
