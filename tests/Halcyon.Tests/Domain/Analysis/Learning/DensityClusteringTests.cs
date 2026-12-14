using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class DensityClusteringTests
{
    private static List<(double X, double Y)> Blob(double cx, double cy) =>
        [(cx, cy), (cx + 0.5, cy), (cx, cy + 0.5), (cx + 0.5, cy + 0.5), (cx + 0.25, cy + 0.25)];

    [Fact]
    public void ItFindsSeparateDenseGroups()
    {
        var points = Blob(0, 0).Concat(Blob(10, 10)).ToList();

        var result = DensityClustering.Cluster(points, 1, 3);

        Assert.Equal([5, 5], result.Sizes);
        Assert.Equal(0, result.NoiseCount);
        Assert.Equal(0, result.Assignments[0]);
        Assert.Equal(1, result.Assignments[5]);
    }

    [Fact]
    public void LonelyPointsAreNoise()
    {
        var points = Blob(0, 0).Append((50, 50)).ToList();

        var result = DensityClustering.Cluster(points, 1, 3);

        Assert.Equal(1, result.NoiseCount);
        Assert.Equal(DensityClustering.Noise, result.Assignments[5]);
    }

    [Fact]
    public void AChainOfPointsFormsOneClusterOfAnyShape()
    {
        var chain = Enumerable.Range(0, 20).Select(i => ((double)i, 0.0)).ToList();

        Assert.Equal([20], DensityClustering.Cluster(chain, 1.1, 3).Sizes);
    }

    [Fact]
    public void BorderPointsJoinTheClusterThatReachesThem()
    {
        var points = Blob(0, 0).Append((1.2, 0)).ToList();

        var result = DensityClustering.Cluster(points, 0.8, 4);

        Assert.Equal([6], result.Sizes);
    }

    [Fact]
    public void AMinimumOfOneMakesEveryPointACluster() =>
        Assert.Equal(3, DensityClustering.Cluster([(0, 0), (10, 0), (20, 0)], 1, 1).Sizes.Count);

    [Fact]
    public void ARenderedPlotMarksClustersAndNoise()
    {
        var points = Blob(0, 0).Append((50, 50)).ToList();
        var lines = DensityClustering.Render(points, DensityClustering.Cluster(points, 1, 3), 30, 12);

        Assert.Contains(lines, l => l.Contains('1'));
        Assert.Contains(lines, l => l.Contains('.'));
        Assert.Contains("1: 5 points around (0.25, 0.25)", lines);
        Assert.Equal(". : 1 noise point", lines[^1]);
    }

    [Theory]
    [InlineData(0.0, 3)]
    [InlineData(-1.0, 3)]
    [InlineData(1.0, 0)]
    public void BadParametersAreRefused(double radius, int minimum) => Assert.Throws<ArgumentException>(() => DensityClustering.Cluster([(0, 0)], radius, minimum));

    [Fact]
    public void NoPointsAreRefused() => Assert.Throws<ArgumentException>(() => DensityClustering.Cluster([], 1, 3));

    [Fact]
    public void BadPlotSizesAreRefused()
    {
        var points = Blob(0, 0);
        var result = DensityClustering.Cluster(points, 1, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => DensityClustering.Render(points, result, 1, 12));
    }
}
