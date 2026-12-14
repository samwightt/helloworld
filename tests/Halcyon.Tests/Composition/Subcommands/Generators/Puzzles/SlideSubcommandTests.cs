using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class SlideSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SlideSubcommand(), args);

    [Fact]
    public void ItScramblesDeterministically()
    {
        var first = Run("--seed", "4");
        Assert.Equal(ExitCode.Success, first.Code);
        Assert.Equal(first.Out, Run("--seed", "4").Out);
        Assert.Contains("_", first.Out);
    }

    [Fact]
    public void SolveListsTheBlankMoves()
    {
        var (code, output, _) = Run("--board", "1 2 3/4 5 6/0 7 8", "--solve");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("2 moves (blank direction): RR", output);
    }

    [Fact]
    public void StepsShowsEachPosition()
    {
        var (_, output, _) = Run("--board", "1 2 3/4 5 6/0 7 8", "--solve", "--steps");

        Assert.Contains("after move 1 (R):", output);
        Assert.Contains("after move 2 (R):", output);
    }

    [Fact]
    public void ASolvedBoardIsReported()
    {
        Assert.Contains("already solved", Run("--board", "1 2 3/4 5 6/7 8 0", "--solve").Out);
    }

    [Fact]
    public void AnUnreachablePositionIsReported()
    {
        var (code, output, _) = Run("--board", "1 2 3/4 5 6/8 7 0", "--solve");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("no solution", output);
    }

    [Theory]
    [InlineData("--board", "1 2 3")]
    [InlineData("--size", "5")]
    [InlineData("--shuffle", "-1")]
    [InlineData("--steps", "")]
    public void BadInputIsRefused(string option, string value)
    {
        var args = value.Length == 0 ? new[] { option } : new[] { option, value };
        var (code, _, error) = Run(args);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }

    [Fact]
    public void BoardCannotBeCombinedWithSize() => Assert.Equal(ExitCode.Of(2), Run("--board", "1 2 3 0", "--size", "2").Code);
}
