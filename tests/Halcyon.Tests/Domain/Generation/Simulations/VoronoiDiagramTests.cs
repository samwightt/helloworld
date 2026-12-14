using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class VoronoiDiagramTests
{
    private static VoronoiDiagram Make(int sites = 5, VoronoiMetric metric = VoronoiMetric.Euclidean, int seed = 1) =>
        VoronoiDiagram.Create(30, 12, sites, metric, new Random(seed));

    [Fact]
    public void ItIsRepeatableForASeed() => Assert.Equal(Make(seed: 4).Render(false), Make(seed: 4).Render(false));

    [Theory]
    [InlineData((int)VoronoiMetric.Euclidean)]
    [InlineData((int)VoronoiMetric.Manhattan)]
    [InlineData((int)VoronoiMetric.Chebyshev)]
    public void EverySiteOwnsItsOwnCellAndTheAreasFillTheGrid(int metric)
    {
        var diagram = Make(7, (VoronoiMetric)metric);

        for (var site = 0; site < diagram.Sites.Count; site++)
        {
            Assert.Equal(site, diagram.OwnerOf(diagram.Sites[site].X, diagram.Sites[site].Y));
        }

        Assert.Equal(30 * 12, diagram.Areas().Sum());
        Assert.All(diagram.Areas(), area => Assert.True(area > 0));
    }

    [Fact]
    public void ASingleSiteOwnsEverything()
    {
        var diagram = Make(1);

        Assert.Equal([30 * 12], diagram.Areas());
        Assert.DoesNotContain(diagram.Render(true), line => line.Contains('.'));
    }

    [Fact]
    public void FillModeLabelsRegionsAndCapitalisesSites()
    {
        var text = string.Concat(Make(3).Render(false));

        Assert.All(text, c => Assert.Contains(c, "abcABC*"));
        Assert.Equal(3, text.Count(char.IsUpper));
    }

    [Fact]
    public void BorderModeDrawsOnlyBordersAndSites()
    {
        var text = string.Concat(Make(4).Render(true));

        Assert.All(text, c => Assert.Contains(c, " .#"));
        Assert.Equal(4, text.Count(c => c == '#'));
        Assert.Contains('.', text);
    }

    [Fact]
    public void TheMetricsDrawDifferentRegions() =>
        Assert.NotEqual(Make(6, VoronoiMetric.Manhattan).Render(false), Make(6, VoronoiMetric.Chebyshev).Render(false));

    [Fact]
    public void LabelsRunFromLowerToUpperCase()
    {
        Assert.Equal('a', VoronoiDiagram.Label(0));
        Assert.Equal('A', VoronoiDiagram.Label(26));
    }

    [Theory]
    [InlineData(3, 10, 3)]
    [InlineData(10, 201, 3)]
    [InlineData(10, 10, 0)]
    [InlineData(10, 10, 53)]
    public void OutOfRangeShapesAreRefused(int width, int height, int sites) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => VoronoiDiagram.Create(width, height, sites, VoronoiMetric.Euclidean, new Random(1)));
}
