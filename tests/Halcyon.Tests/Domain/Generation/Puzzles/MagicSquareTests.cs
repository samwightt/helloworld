using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class MagicSquareTests
{
    [Theory]
    [MemberData(nameof(Orders))]
    public void EveryOrderBuildsAGenuineMagicSquare(int order) => Assert.True(MagicSquare.IsMagic(MagicSquare.Build(order)));

    public static TheoryData<int> Orders() => [.. Enumerable.Range(MagicSquare.LeastOrder, MagicSquare.MostOrder - MagicSquare.LeastOrder + 1)];

    [Fact]
    public void TheThreeSquareIsTheLoShu() =>
        Assert.Equal(["8 1 6", "3 5 7", "4 9 2"], MagicSquare.Render(MagicSquare.Build(3)));

    [Theory]
    [InlineData(3, 15)]
    [InlineData(4, 34)]
    [InlineData(8, 260)]
    public void TheConstantFollowsTheFormula(int order, int expected) => Assert.Equal(expected, MagicSquare.Constant(order));

    [Fact]
    public void RenderRightAlignsToTheWidestNumber()
    {
        var lines = MagicSquare.Render(MagicSquare.Build(4));

        Assert.Equal(4, lines.Count);
        Assert.Equal("16  2  3 13", lines[0]);
    }

    [Fact]
    public void IsMagicRejectsBrokenSquares()
    {
        var square = MagicSquare.Build(4);
        (square[0, 0], square[0, 1]) = (square[0, 1], square[0, 0]);

        Assert.False(MagicSquare.IsMagic(square));
        Assert.False(MagicSquare.IsMagic(new int[2, 3]));
        Assert.False(MagicSquare.IsMagic(new int[0, 0]));
        Assert.False(MagicSquare.IsMagic(new int[3, 3]));
    }

    [Fact]
    public void OrdersOutOfRangeAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MagicSquare.Build(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => MagicSquare.Build(32));
    }
}
