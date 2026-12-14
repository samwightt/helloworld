using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class KnightsTourTests
{
    private static void AssertValidTour(int[][] board)
    {
        var size = board.Length;
        var squares = board.SelectMany((row, r) => row.Select((move, c) => (Move: move, Row: r, Column: c))).OrderBy(square => square.Move).ToList();
        Assert.Equal(Enumerable.Range(1, size * size), squares.Select(square => square.Move));
        for (var index = 1; index < squares.Count; index++)
        {
            var (dRow, dColumn) = (Math.Abs(squares[index].Row - squares[index - 1].Row), Math.Abs(squares[index].Column - squares[index - 1].Column));
            Assert.Equal(2, dRow * dColumn);
        }
    }

    [Theory]
    [InlineData(1, 0, 0)]
    [InlineData(5, 0, 0)]
    [InlineData(6, 2, 3)]
    [InlineData(8, 7, 0)]
    [InlineData(8, 3, 4)]
    [InlineData(12, 0, 0)]
    public void ItFindsAValidTourStartingWhereAsked(int size, int row, int column)
    {
        var tour = KnightsTour.Find(size, row, column);

        Assert.NotNull(tour);
        Assert.Equal(1, tour[row][column]);
        AssertValidTour(tour);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void BoardsWithoutATourReportNone(int size) => Assert.Null(KnightsTour.Find(size, 0, 0));

    [Fact]
    public void ARenderedTourAlignsTheNumbers() =>
        Assert.Equal("1", KnightsTour.Render(KnightsTour.Find(1, 0, 0)!));

    [Fact]
    public void ARenderedTourPadsToTheWidestNumber() =>
        Assert.All(KnightsTour.Render(KnightsTour.Find(5, 0, 0)!).Split('\n'), line => Assert.Equal(14, line.Length));

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(17, 0, 0)]
    [InlineData(5, 5, 0)]
    [InlineData(5, 0, -1)]
    public void BadArgumentsAreRejected(int size, int row, int column) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => KnightsTour.Find(size, row, column));
}
