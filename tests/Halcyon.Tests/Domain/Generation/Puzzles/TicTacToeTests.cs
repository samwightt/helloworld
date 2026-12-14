using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class TicTacToeTests
{
    [Fact]
    public void AnEmptyBoardIsADrawWhateverXPlays()
    {
        var moves = TicTacToe.Parse(".........").Moves();

        Assert.Equal(9, moves.Count);
        Assert.All(moves, move => Assert.Equal(TicTacToe.Outcome.Draw, move.Outcome));
    }

    [Fact]
    public void AnImmediateWinIsFoundAndBlockingMatters()
    {
        var moves = TicTacToe.Parse("XX.OO....").Moves();

        Assert.Equal(TicTacToe.Outcome.Win, moves.Single(move => move.Cell == 3).Outcome);
        Assert.NotEqual(TicTacToe.Outcome.Win, moves.Single(move => move.Cell == 9).Outcome);
    }

    [Fact]
    public void AForkIsAWinningMove()
    {
        var moves = TicTacToe.Parse("XO.X..O..").Moves();

        Assert.Equal(TicTacToe.Outcome.Win, moves.Single(move => move.Cell == 5).Outcome);
        Assert.Equal(TicTacToe.Outcome.Lose, moves.Single(move => move.Cell == 3).Outcome);
    }

    [Fact]
    public void WhoseTurnFollowsTheCounts()
    {
        Assert.Equal('X', TicTacToe.Parse("XO.......").ToMove);
        Assert.Equal('O', TicTacToe.Parse("X........").ToMove);
    }

    [Fact]
    public void FinishedGamesHaveNoMoves()
    {
        var won = TicTacToe.Parse("XXXOO....");
        var drawn = TicTacToe.Parse("XOXXOOOXX");

        Assert.Equal('X', won.Winner);
        Assert.Empty(won.Moves());
        Assert.True(drawn.IsFull);
        Assert.Null(drawn.Winner);
        Assert.Empty(drawn.Moves());
    }

    [Fact]
    public void InputMayBeRowsWithSpacesLowercaseAndAlternativeBlanks() =>
        Assert.Equal("X O .\n. . .\n. . .", TicTacToe.Parse("x o _\n- . .\n. . .").Render());

    [Fact]
    public void RenderDrawsThreeRows() => Assert.Equal("X O .\n. . .\n. . .", TicTacToe.Parse("XO.......").Render());

    [Theory]
    [InlineData("XO")]
    [InlineData("XOQ......")]
    [InlineData("XXX......")]
    [InlineData("OOO.X....")]
    [InlineData("XXXOOO...")]
    [InlineData("XXXOO.O..")]
    public void ImpossibleBoardsAreRefused(string board) => Assert.Throws<FormatException>(() => TicTacToe.Parse(board));
}
