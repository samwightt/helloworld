using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Games;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Games;

public class TictactoeSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new TictactoeSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItScoresEveryMoveAndMarksTheBest() =>
        Assert.Equal(
            ["X O .", "X . .", "O . .", "X to move", "  square 3: lose", "  square 5: win *", "  square 6: lose", "  square 8: draw", "  square 9: lose", "perfect play: X can force a win (* marks the best moves)"],
            Lines(Run("XO.X..O..").Out));

    [Fact]
    public void RowsMayBeSeparateArguments() => Assert.Contains("square 3: win *", Run("XX.", "OO.", "...").Out);

    [Fact]
    public void NoBoardMeansANewGameThatIsADraw()
    {
        var output = Run().Out;

        Assert.Contains("X to move", output);
        Assert.Contains("X can force a draw", output);
    }

    [Fact]
    public void AWonBoardIsReported() => Assert.Contains("X has won", Run("XXXOO....").Out);

    [Fact]
    public void ADrawnBoardIsReported() => Assert.Contains("drawn", Run("XOXXOOOXX").Out);

    [Theory]
    [InlineData("XO")]
    [InlineData("XXX......")]
    [InlineData("--bogus")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
