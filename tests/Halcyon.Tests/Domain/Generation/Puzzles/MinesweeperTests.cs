using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class MinesweeperTests
{
    private static string[] Rows(string drawing) => drawing.Split('\n');

    [Fact]
    public void ItPlacesTheRequestedNumberOfMines() =>
        Assert.Equal(10, Minesweeper.Create(9, 9, 10, new Random(1)).Render(true).Count(c => c == '*'));

    [Fact]
    public void EveryCountMatchesTheMinesAroundIt()
    {
        var rows = Rows(Minesweeper.Create(12, 8, 20, new Random(4)).Render(true));

        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '*')
                {
                    continue;
                }

                var around = 0;
                for (var dr = -1; dr <= 1; dr++)
                {
                    for (var dc = -1; dc <= 1; dc++)
                    {
                        var (r, c) = (row + dr, column + dc);
                        if (r >= 0 && r < rows.Length && c >= 0 && c < rows[r].Length && rows[r][c] == '*')
                        {
                            around++;
                        }
                    }
                }

                Assert.Equal(around == 0 ? '.' : (char)('0' + around), rows[row][column]);
            }
        }
    }

    [Fact]
    public void TheOpeningNeverShowsAMineAndAgreesWithTheSolution()
    {
        var game = Minesweeper.Create(9, 9, 10, new Random(2));
        var (hidden, solved) = (Rows(game.Render(false)), Rows(game.Render(true)));

        Assert.DoesNotContain(hidden, row => row.Contains('*'));
        for (var row = 0; row < hidden.Length; row++)
        {
            for (var column = 0; column < hidden[row].Length; column++)
            {
                Assert.True(hidden[row][column] == '#' || hidden[row][column] == solved[row][column]);
            }
        }

        Assert.Contains(hidden, row => row.Contains('.'));
    }

    [Fact]
    public void TheOpeningBordersTheClearedRegionWithNumbers()
    {
        var hidden = Rows(Minesweeper.Create(9, 9, 10, new Random(2)).Render(false));

        Assert.Equal("####1....", hidden[0]);
    }

    [Fact]
    public void TheSameSeedGivesTheSameBoard() =>
        Assert.Equal(Minesweeper.Create(9, 9, 10, new Random(7)).Render(false), Minesweeper.Create(9, 9, 10, new Random(7)).Render(false));

    [Fact]
    public void ABoardWithNoEmptySquareOpensNothing()
    {
        var game = Minesweeper.Create(3, 3, 8, new Random(1));

        Assert.All(Rows(game.Render(false)), row => Assert.Equal("###", row));
    }

    [Theory]
    [InlineData(2, 9, 1)]
    [InlineData(9, 41, 1)]
    [InlineData(9, 9, 0)]
    [InlineData(9, 9, 81)]
    public void OutOfRangeSettingsAreRejected(int width, int height, int mines) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Minesweeper.Create(width, height, mines, new Random(1)));
}
