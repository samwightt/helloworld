using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class QqSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new QqSubcommand(), args, input);

    [Fact]
    public void ItDrawsAPlotAndReportsStraightness()
    {
        var (code, output, _) = Run("-2 -1 -1 0 0 0 0 1 1 2", "--width", "40", "--height", "12");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("o", string.Concat(lines.SkipLast(1)));
        Assert.Contains("straightness r = 0.9", lines[^1]);
        Assert.True(lines.Length >= 10);
    }

    [Theory]
    [InlineData("1 2")]
    [InlineData("3 3 3")]
    [InlineData("a b c")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--width", "1")]
    [InlineData("--height", "5000")]
    public void BadSizesExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("1 2 3", option, value).Code);
}
