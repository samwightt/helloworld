using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class SlidingPuzzleTests
{
    [Fact]
    public void TheSolvedBoardNeedsNoMoves() => Assert.Equal(string.Empty, SlidingPuzzle.Solve(SlidingPuzzle.Solved(3)));

    [Fact]
    public void TheHardestEightPuzzlePositionTakesThirtyOneMoves()
    {
        var tiles = SlidingPuzzle.Parse("8 6 7/2 5 4/3 0 1");
        var moves = SlidingPuzzle.Solve(tiles)!;

        Assert.Equal(31, moves.Length);
        Assert.Equal(SlidingPuzzle.Solved(3), SlidingPuzzle.Apply(tiles, moves));
    }

    [Theory]
    [InlineData(2, 5)]
    [InlineData(3, 6)]
    [InlineData(4, 7)]
    public void ShuffledBoardsAreSolvable(int size, int seed)
    {
        var tiles = SlidingPuzzle.Shuffle(size, 25, new Random(seed));
        var moves = SlidingPuzzle.Solve(tiles)!;

        Assert.True(SlidingPuzzle.IsSolvable(tiles));
        Assert.True(moves.Length <= 25);
        Assert.Equal(SlidingPuzzle.Solved(size), SlidingPuzzle.Apply(tiles, moves));
    }

    [Theory]
    [InlineData("1 2 3/4 5 6/8 7 0", false)]
    [InlineData("1 2 3/4 5 6/7 0 8", true)]
    [InlineData("2 1/3 0", false)]
    [InlineData("1 2/3 0", true)]
    [InlineData("1 2 3 4/5 6 7 8/9 10 11 12/13 15 14 0", false)]
    [InlineData("1 2 3 4/5 6 7 8/9 10 11 12/13 14 0 15", true)]
    public void SolvabilityFollowsInversionParity(string board, bool expected)
    {
        var tiles = SlidingPuzzle.Parse(board);
        Assert.Equal(expected, SlidingPuzzle.IsSolvable(tiles));
        Assert.Equal(expected, SlidingPuzzle.Solve(tiles) is not null);
    }

    [Fact]
    public void ShufflingZeroMovesLeavesTheSolvedBoard() => Assert.Equal(SlidingPuzzle.Solved(3), SlidingPuzzle.Shuffle(3, 0, new Random(1)));

    [Fact]
    public void RenderAlignsTiles()
    {
        Assert.Equal([" 1  2  3  4", " 5  6  7  8", " 9 10 11 12", "13 14 15  _"], SlidingPuzzle.Render(SlidingPuzzle.Solved(4)));
    }

    [Fact]
    public void ParseAcceptsUnderscoreAsTheBlank() => Assert.Equal([1, 2, 3, 0], SlidingPuzzle.Parse("1,2,3,_"));

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 3 3")]
    [InlineData("1 2 x 0")]
    [InlineData("1 2 3 4 0 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25")]
    public void BadBoardsAreRefused(string text) => Assert.Throws<FormatException>(() => SlidingPuzzle.Parse(text));

    [Fact]
    public void ApplyRefusesImpossibleMoves()
    {
        Assert.Throws<ArgumentException>(() => SlidingPuzzle.Apply(SlidingPuzzle.Solved(3), "D"));
        Assert.Throws<ArgumentException>(() => SlidingPuzzle.Apply(SlidingPuzzle.Solved(3), "X"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void ShuffleRefusesBadSizes(int size) => Assert.Throws<ArgumentOutOfRangeException>(() => SlidingPuzzle.Shuffle(size, 5, new Random(1)));
}
