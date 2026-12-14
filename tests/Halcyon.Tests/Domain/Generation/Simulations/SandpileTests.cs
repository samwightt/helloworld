using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class SandpileTests
{
    [Fact]
    public void Settle_LeavesSmallPilesAlone()
    {
        var heights = Sandpile.Settle(3, 3);

        Assert.Equal(3, heights[1, 1]);
        Assert.Equal(3, heights.Cast<int>().Sum());
    }

    [Fact]
    public void Settle_TopplesFourGrainsIntoTheNeighbours()
    {
        var heights = Sandpile.Settle(3, 4);

        Assert.Equal(0, heights[1, 1]);
        Assert.Equal(1, heights[0, 1]);
        Assert.Equal(1, heights[1, 0]);
        Assert.Equal(1, heights[1, 2]);
        Assert.Equal(1, heights[2, 1]);
    }

    [Fact]
    public void Settle_NeverLeavesAStableCellAboveThree()
    {
        var heights = Sandpile.Settle(21, 5000);

        Assert.All(heights.Cast<int>(), height => Assert.InRange(height, 0, 3));
    }

    [Fact]
    public void Settle_IsSymmetric()
    {
        var heights = Sandpile.Settle(21, 2000);

        for (var row = 0; row < 21; row++)
        {
            for (var column = 0; column < 21; column++)
            {
                Assert.Equal(heights[row, column], heights[column, row]);
                Assert.Equal(heights[row, column], heights[20 - row, 20 - column]);
            }
        }
    }

    [Fact]
    public void Settle_LosesGrainsOffTheEdge() => Assert.True(Sandpile.Settle(5, 1000).Cast<int>().Sum() < 1000);

    [Theory]
    [InlineData(2, 1)]
    [InlineData(4, 1)]
    [InlineData(83, 1)]
    [InlineData(5, -1)]
    [InlineData(5, Sandpile.MaximumGrains + 1)]
    public void Settle_RejectsBadArguments(int size, int grains) => Assert.Throws<ArgumentOutOfRangeException>(() => Sandpile.Settle(size, grains));

    [Fact]
    public void Render_DrawsEachHeightWithItsGlyphAndTrimsTheRows() =>
        Assert.Equal("  *\n.#\n", Sandpile.Render(new[,] { { 0, 0, 2 }, { 1, 3, 0 }, { 0, 0, 0 } }, " .*#"));

    [Fact]
    public void Render_RejectsAWrongGlyphCount() => Assert.Throws<ArgumentException>(() => Sandpile.Render(new int[3, 3], "abc"));

    [Fact]
    public void Render_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => Sandpile.Render(null!, " .*#"));
        Assert.Throws<ArgumentNullException>(() => Sandpile.Render(new int[3, 3], null!));
    }
}
