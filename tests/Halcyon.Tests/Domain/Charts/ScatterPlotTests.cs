using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class ScatterPlotTests
{
    private static readonly (double X, double Y)[] Points = [(0, 0), (5, 5), (10, 10)];

    [Fact]
    public void PointsAppearAtTheirCornersAndTheFooterGivesTheRanges()
    {
        var lines = ScatterPlot.Render(Points, null, 21, 11);

        Assert.Equal('o', lines[10][0]);
        Assert.Equal('o', lines[5][10]);
        Assert.Equal('o', lines[0][20]);
        Assert.Equal("x from 0 to 10, y from 0 to 10  (o data)", lines[^1]);
    }

    [Fact]
    public void ACurveIsDrawnUnderThePoints()
    {
        var lines = ScatterPlot.Render(Points, x => x, 21, 11);

        Assert.Equal('o', lines[5][10]);
        Assert.EndsWith("(o data, * fit)", lines[^1]);
        Assert.True(lines.Take(11).Sum(line => line.Count(c => c == '*')) >= 10);
    }

    [Fact]
    public void AConstantDataSetIsPaddedSoItCanBeDrawn()
    {
        var lines = ScatterPlot.Render([(3, 7)], null, 11, 11);

        Assert.Contains('o', string.Concat(lines.Take(11)));
        Assert.StartsWith("x from 2 to 4, y from 6 to 8", lines[^1]);
    }

    [Fact]
    public void UndefinedCurveValuesAreSkipped() =>
        Assert.Contains('o', string.Concat(ScatterPlot.Render(Points, x => x < 5 ? double.NaN : x, 21, 11).Take(11)));

    [Fact]
    public void NoPointsOrBadSizesAreRefused()
    {
        Assert.Throws<ArgumentException>(() => ScatterPlot.Render([], null, 20, 20));
        Assert.Throws<ArgumentOutOfRangeException>(() => ScatterPlot.Render(Points, null, 9, 20));
        Assert.Throws<ArgumentOutOfRangeException>(() => ScatterPlot.Render(Points, null, 20, 201));
    }
}
