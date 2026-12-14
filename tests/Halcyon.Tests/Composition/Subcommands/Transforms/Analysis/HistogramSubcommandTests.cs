using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class HistogramSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new HistogramSubcommand(), args, input);

    [Fact]
    public void ItDrawsOneBarPerBin()
    {
        var (code, output, _) = Run("1 1 2 3 3 3", "--bins", "3", "--width", "12");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(4, lines.Length);
        Assert.StartsWith("1 up to 1.667", lines[0]);
        Assert.Contains("2.333 to 3", lines[2]);
        Assert.Equal("6 values in 3 bins", lines[3]);
    }

    [Fact]
    public void BinsAreChosenWhenNotGiven()
    {
        var lines = Run(string.Join(' ', Enumerable.Range(1, 100))).Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.True(lines.Length > 3);
        Assert.Equal($"100 values in {lines.Length - 1} bins", lines[^1]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1 x")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--bins", "201")]
    [InlineData("--width", "201")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("1 2 3", option, value).Code);
}
