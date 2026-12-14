using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class PegSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PegSubcommand(), args);

    [Fact]
    public void ItDrawsTheEnglishBoardByDefault()
    {
        var (code, output, _) = Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("o o o . o o o", output);
    }

    [Fact]
    public void SolveListsTheJumps()
    {
        var (code, output, _) = Run("--solve");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("31 jumps: D2-D4", output);
    }

    [Fact]
    public void TheTriangleSolvesWithSteps()
    {
        var (code, output, _) = Run("--board", "triangle", "--solve", "--steps");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("13 jumps", output);
        Assert.Contains("after jump 13", output);
    }

    [Fact]
    public void AHoleMovesTheStart()
    {
        Assert.StartsWith("    o o o", Run("--hole", "D3").Out);
        Assert.Contains("o o . o o o o", Run("--hole", "C4").Out);
    }

    [Theory]
    [InlineData("--board", "hexagon")]
    [InlineData("--hole", "Z9")]
    [InlineData("--steps", "")]
    public void BadInputIsRefused(string option, string value)
    {
        var args = value.Length == 0 ? new[] { option } : new[] { option, value };
        var (code, _, error) = Run(args);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }
}
