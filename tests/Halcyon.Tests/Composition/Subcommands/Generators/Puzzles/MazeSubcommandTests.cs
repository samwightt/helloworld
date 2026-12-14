using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class MazeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new MazeSubcommand(), args);

    [Fact]
    public void ItDrawsTheDefaultSize()
    {
        var (code, output, _) = Run("--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(17, output.TrimEnd().Split('\n').Length);
    }

    [Fact]
    public void ItHonoursTheSizeAndTheSeed()
    {
        Assert.Equal(7, Run("--width", "4", "--height", "3", "--seed", "1").Out.TrimEnd().Split('\n').Length);
        Assert.Equal(Run("--seed", "8").Out, Run("--seed", "8").Out);
    }

    [Fact]
    public void SolveMarksTheRoute()
    {
        Assert.DoesNotContain('.', Run("--seed", "1").Out);
        Assert.Contains('.', Run("--seed", "1", "--solve").Out);
    }

    [Theory]
    [InlineData("--width 1")]
    [InlineData("--height 61")]
    [InlineData("--width x")]
    [InlineData("extra")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon maze", error);
    }
}
