using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class DiffusionAggregationTests
{
    private static DiffusionAggregation Grow(int particles = 60, int stickiness = 100, int seed = 1) =>
        DiffusionAggregation.Grow(21, 15, particles, stickiness, new Random(seed));

    [Fact]
    public void ItIsRepeatableForASeed() => Assert.Equal(Grow(seed: 5).Render(true), Grow(seed: 5).Render(true));

    [Fact]
    public void WithoutParticlesOnlyTheSeedRemains()
    {
        var cluster = Grow(0);

        Assert.Equal(1, cluster.Placed);
        Assert.Equal(1, cluster.Order[7, 10]);
        Assert.Equal(1, cluster.Order.Cast<int>().Count(cell => cell != 0));
    }

    [Fact]
    public void ArrivalNumbersAreDistinctAndEveryParticleTouchesAnEarlierOne()
    {
        var cluster = Grow();
        var order = cluster.Order;
        var cells = order.Cast<int>().Where(cell => cell != 0).ToList();

        Assert.Equal(cluster.Placed, cells.Count);
        Assert.Equal(cells.Count, cells.Distinct().Count());
        Assert.True(cluster.Placed > 10);
        for (var y = 0; y < order.GetLength(0); y++)
        {
            for (var x = 0; x < order.GetLength(1); x++)
            {
                if (order[y, x] > 1)
                {
                    Assert.True(EarlierNeighbour(order, x, y), $"({x},{y}) is detached");
                }
            }
        }
    }

    [Fact]
    public void PlainModeUsesOneCharacterAndShadedModeSeveral()
    {
        var cluster = Grow(200);

        Assert.All(string.Concat(cluster.Render(false)), c => Assert.Contains(c, " #"));
        Assert.True(string.Concat(cluster.Render(true)).Distinct().Count() > 2);
    }

    [Fact]
    public void TheSeedIsTheDarkestShade() => Assert.Equal('@', Grow().Render(true)[7][10]);

    [Fact]
    public void LowStickinessStillGrowsAClusterConnectedToTheSeed() => Assert.True(Grow(40, 5, 3).Placed > 1);

    [Theory]
    [InlineData(4, 10, 5, 100)]
    [InlineData(10, 201, 5, 100)]
    [InlineData(10, 10, -1, 100)]
    [InlineData(10, 10, 20_001, 100)]
    [InlineData(10, 10, 5, 0)]
    [InlineData(10, 10, 5, 101)]
    public void OutOfRangeArgumentsAreRefused(int width, int height, int particles, int stickiness) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => DiffusionAggregation.Grow(width, height, particles, stickiness, new Random(1)));

    private static bool EarlierNeighbour(int[,] order, int x, int y)
    {
        foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            var (nx, ny) = (x + dx, y + dy);
            if (nx >= 0 && ny >= 0 && nx < order.GetLength(1) && ny < order.GetLength(0) && order[ny, nx] != 0 && order[ny, nx] < order[y, x])
            {
                return true;
            }
        }

        return false;
    }
}
