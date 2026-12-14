using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class PercentileSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new PercentileSubcommand(), args, input);

    [Fact]
    public void ItPrintsTheDefaultSummary()
    {
        var (code, output, _) = Run("1 2 3 4 5");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(8, lines.Length);
        Assert.Equal("0th percentile: 1", lines[0]);
        Assert.Equal("50th percentile: 3", lines[2]);
        Assert.Equal("100th percentile: 5", lines[^1]);
    }

    [Fact]
    public void AtAndOfAnswerBothQuestions()
    {
        var (_, output, _) = Run("1 2 3 4 5", "--at", "50", "--at", "87.5", "--of", "3", "--of", "3.5");

        Assert.Equal(
            ["50th percentile: 3", "87.5th percentile: 4.5", "3 is at the 50th percentile", "3.5 is at the 60th percentile"],
            output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void OfAloneSkipsTheDefaultSummary() => Assert.Single(Run("1 2 3 4 5", "--of", "2").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Theory]
    [InlineData("")]
    [InlineData("a b")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--at", "101")]
    [InlineData("--at", "-1")]
    [InlineData("--at", "x")]
    [InlineData("--of", "x")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("1 2 3", option, value).Code);
}
