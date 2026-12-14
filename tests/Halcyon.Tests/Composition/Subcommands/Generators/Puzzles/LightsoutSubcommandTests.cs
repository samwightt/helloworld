using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class LightsoutSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new LightsoutSubcommand(), args);

    [Fact]
    public void ItDrawsASeededPuzzleDeterministically()
    {
        var first = Run("--size", "4", "--seed", "7");
        Assert.Equal(ExitCode.Success, first.Code);
        Assert.Equal(first.Out, Run("--size", "4", "--seed", "7").Out);
        Assert.Equal(4, first.Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Fact]
    public void SolveMarksTheCellsToPress()
    {
        var (code, output, _) = Run("--board", "#../.#./..#", "--solve");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("3 presses", output);
        Assert.Contains("X..", output);
    }

    [Fact]
    public void AnUnsolvableBoardIsReported()
    {
        var (code, output, _) = Run("--board", "#.../..../..../....", "--solve");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("no solution", output);
    }

    [Theory]
    [InlineData("--board", "#.")]
    [InlineData("--size", "1")]
    [InlineData("--size", "13")]
    public void BadInputIsRefused(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }

    [Fact]
    public void BoardCannotBeCombinedWithSize()
    {
        Assert.Equal(ExitCode.Of(2), Run("--board", "#./.#", "--size", "3").Code);
    }
}
