using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class LightsOutTests
{
    private static bool Dark(bool[,] board) => board.Cast<bool>().All(light => !light);

    [Fact]
    public void PressingFlipsTheCellAndItsNeighbours()
    {
        var board = LightsOut.Parse(".../.../...");
        LightsOut.Press(board, 0, 0);
        Assert.Equal(["##.", "#..", "..."], LightsOut.Render(board));
    }

    [Fact]
    public void ADarkBoardNeedsNoPresses()
    {
        var presses = LightsOut.Solve(LightsOut.Parse(".../.../..."))!;
        Assert.Equal(["...", "...", "..."], LightsOut.Render(presses));
    }

    [Fact]
    public void APlusShapeIsSolvedByPressingTheCentre()
    {
        var board = LightsOut.Parse(".#./###/.#.");
        Assert.Equal(["...", ".X.", "..."], LightsOut.Render(new bool[3, 3], LightsOut.Solve(board)));
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(5, 3)]
    [InlineData(6, 4)]
    [InlineData(9, 5)]
    public void RandomPuzzlesAreSolvedByTheSolution(int size, int seed)
    {
        var board = LightsOut.Random(size, new Random(seed));
        var presses = LightsOut.Solve(board)!;
        var copy = (bool[,])board.Clone();
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                if (presses[row, column])
                {
                    LightsOut.Press(copy, row, column);
                }
            }
        }

        Assert.True(Dark(copy));
    }

    [Fact]
    public void ALoneCornerLightOnAFourByFourBoardIsUnsolvable()
    {
        Assert.Null(LightsOut.Solve(LightsOut.Parse("#.../..../..../....")));
    }

    [Fact]
    public void TheSolutionUsesTheFewestPresses()
    {
        // The 5x5 board has a two-dimensional null space; the all-lit board is solved by 15 presses
        // in the minimal form, and never by more than the particular solution would need.
        var board = LightsOut.Parse("#####/#####/#####/#####/#####");
        var count = LightsOut.Solve(board)!.Cast<bool>().Count(p => p);
        Assert.Equal(15, count);
    }

    [Theory]
    [InlineData("#")]
    [InlineData("##/#")]
    [InlineData("#?/..")]
    public void BadBoardsAreRefused(string text) => Assert.Throws<FormatException>(() => LightsOut.Parse(text));

    [Theory]
    [InlineData(1)]
    [InlineData(13)]
    public void SizesOutOfRangeAreRefused(int size) => Assert.Throws<ArgumentOutOfRangeException>(() => LightsOut.Random(size, new Random(1)));
}
