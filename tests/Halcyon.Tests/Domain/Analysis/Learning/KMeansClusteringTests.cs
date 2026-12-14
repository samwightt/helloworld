using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class KMeansClusteringTests
{
    private static IReadOnlyList<(double X, double Y)> ThreeBlobs()
    {
        var random = new Random(7);
        var points = new List<(double, double)>();
        foreach (var (cx, cy) in new[] { (0.0, 0.0), (10.0, 0.0), (5.0, 10.0) })
        {
            for (var i = 0; i < 30; i++)
            {
                points.Add((cx + random.NextDouble() - 0.5, cy + random.NextDouble() - 0.5));
            }
        }

        return points;
    }

    [Fact]
    public void ItFindsWellSeparatedBlobs()
    {
        var result = KMeansClustering.Cluster(ThreeBlobs(), 3, new Random(1));

        Assert.Equal([30, 30, 30], result.Sizes);
        Assert.All(result.Centroids, c => Assert.True(
            (Math.Abs(c.X) < 0.5 && Math.Abs(c.Y) < 0.5) || (Math.Abs(c.X - 10) < 0.5 && Math.Abs(c.Y) < 0.5) || (Math.Abs(c.X - 5) < 0.5 && Math.Abs(c.Y - 10) < 0.5)));
        Assert.InRange(result.SumOfSquares, 8, 25);
    }

    [Fact]
    public void OneClusterIsTheMean()
    {
        var result = KMeansClustering.Cluster([(0, 0), (2, 0), (4, 6)], 1, new Random(1));

        Assert.Equal(2, result.Centroids[0].X, 9);
        Assert.Equal(2, result.Centroids[0].Y, 9);
        Assert.Equal(new[] { 0, 0, 0 }, result.Assignments);
    }

    [Fact]
    public void AsManyClustersAsPointsIsPerfect()
    {
        var result = KMeansClustering.Cluster([(0, 0), (5, 5), (9, 1)], 3, new Random(2));

        Assert.Equal(0, result.SumOfSquares, 9);
        Assert.Equal([1, 1, 1], result.Sizes);
    }

    [Fact]
    public void IdenticalPointsStillCluster()
    {
        var result = KMeansClustering.Cluster([(1, 1), (1, 1), (1, 1), (1, 1)], 2, new Random(3));

        Assert.Equal(0, result.SumOfSquares, 9);
        Assert.Equal(4, result.Sizes.Sum());
    }

    [Fact]
    public void TheElbowFallsAndBendsAtTheTrueK()
    {
        var elbow = KMeansClustering.Elbow(ThreeBlobs(), 6, 1);

        Assert.Equal(6, elbow.Count);
        Assert.True(elbow[0] > elbow[1] && elbow[1] > elbow[2]);
        Assert.True(elbow[1] - elbow[2] > 10 * (elbow[2] - elbow[3]));
    }

    [Fact]
    public void RenderDrawsDigitsCentresAndASummaryPerCluster()
    {
        var points = ThreeBlobs();
        var lines = KMeansClustering.Render(points, KMeansClustering.Cluster(points, 3, new Random(1)), 40, 12);

        Assert.Equal(15, lines.Count);
        var picture = string.Join('\n', lines.Take(12));
        Assert.Contains('X', picture);
        Assert.All("123", digit => Assert.Contains(digit, picture));
        Assert.StartsWith("1: 30 points around (", lines[12]);
    }

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => KMeansClustering.Cluster([(0, 0)], 0, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => KMeansClustering.Cluster([(0, 0)], 10, new Random()));
        Assert.Throws<ArgumentException>(() => KMeansClustering.Cluster([(0, 0)], 2, new Random()));
        Assert.Throws<ArgumentException>(() => KMeansClustering.Cluster(new (double, double)[20_001], 1, new Random()));
        var result = KMeansClustering.Cluster([(0, 0), (1, 1)], 1, new Random());
        Assert.Throws<ArgumentOutOfRangeException>(() => KMeansClustering.Render([(0, 0), (1, 1)], result, 5, 12));
    }
}
