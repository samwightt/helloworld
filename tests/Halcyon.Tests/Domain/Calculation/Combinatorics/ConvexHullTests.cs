using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class ConvexHullTests
{
    private static ConvexHull.Point[] Points(params (int X, int Y)[] raw) => [.. raw.Select(point => new ConvexHull.Point(point.X, point.Y))];

    [Fact]
    public void TheHullOfASquareWithInteriorAndEdgePointsIsTheSquare()
    {
        var hull = ConvexHull.Hull(Points((0, 0), (4, 0), (4, 4), (0, 4), (2, 2), (2, 0), (1, 3)));

        Assert.Equal(Points((0, 0), (4, 0), (4, 4), (0, 4)), hull);
    }

    [Fact]
    public void CornersRunCounterClockwiseFromTheLeftmostLowestPoint()
    {
        var hull = ConvexHull.Hull(Points((3, 4), (-3, 4), (0, 0)));

        Assert.Equal(Points((-3, 4), (0, 0), (3, 4)), hull);
        Assert.True(ConvexHull.Area(hull) > 0);
    }

    [Fact]
    public void DegenerateInputsGiveOneOrTwoCorners()
    {
        Assert.Equal(Points((5, 5)), ConvexHull.Hull(Points((5, 5), (5, 5))));
        Assert.Equal(Points((1, 1), (3, 3)), ConvexHull.Hull(Points((1, 1), (2, 2), (3, 3))));
    }

    [Fact]
    public void AreaAndPerimeterMatchKnownShapes()
    {
        var square = Points((0, 0), (4, 0), (4, 4), (0, 4));
        var triangle = Points((0, 0), (4, 0), (0, 3));

        Assert.Equal(16, ConvexHull.Area(square));
        Assert.Equal(16, ConvexHull.Perimeter(square));
        Assert.Equal(6, ConvexHull.Area(triangle));
        Assert.Equal(12, ConvexHull.Perimeter(triangle), 9);
        Assert.Equal(0, ConvexHull.Area(Points((1, 1))));
        Assert.Equal(0, ConvexHull.Perimeter(Points((1, 1))));
    }

    [Fact]
    public void EveryInputPointLiesInsideOrOnTheHull()
    {
        var random = new Random(7);
        var points = Enumerable.Range(0, 200).Select(_ => new ConvexHull.Point(random.Next(-50, 51), random.Next(-50, 51))).ToList();

        var hull = ConvexHull.Hull(points);

        Assert.All(points, point => Assert.True(
            Enumerable.Range(0, hull.Count).All(index =>
            {
                var (a, b) = (hull[index], hull[(index + 1) % hull.Count]);
                return (((long)(b.X - a.X) * (point.Y - a.Y)) - ((long)(b.Y - a.Y) * (point.X - a.X))) >= 0;
            })));
    }

    [Fact]
    public void PlotMarksCornersAndOtherPointsTopRowFirst()
    {
        var points = Points((0, 0), (4, 0), (4, 4), (0, 4), (2, 2));

        Assert.Equal(["H...H", ".....", "..*..", ".....", "H...H"], ConvexHull.Plot(points, ConvexHull.Hull(points)));
    }

    [Fact]
    public void ATooBigPlotIsRefused() =>
        Assert.Throws<ArgumentException>(() => ConvexHull.Plot(Points((0, 0), (500, 0)), Points((0, 0), (500, 0))));

    [Fact]
    public void ParseReadsWholeCoordinates() => Assert.Equal(new ConvexHull.Point(3, -4), ConvexHull.Parse("3:-4"));

    [Theory]
    [InlineData("3")]
    [InlineData("a:b")]
    [InlineData("1.5:2")]
    [InlineData("1:2:3")]
    [InlineData("2000000:1")]
    public void ParseRefusesBadPoints(string text) => Assert.Throws<FormatException>(() => ConvexHull.Parse(text));

    [Fact]
    public void HullRefusesBadCounts()
    {
        Assert.Throws<ArgumentException>(() => ConvexHull.Hull([]));
        Assert.Throws<ArgumentException>(() => ConvexHull.Hull(new ConvexHull.Point[ConvexHull.MostPoints + 1]));
    }
}
