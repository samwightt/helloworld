using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class FunctionPlotTests
{
    private static IReadOnlyList<string> Plot(string[] functions, double from = -10, double to = 10, double? low = null, double? high = null) =>
        FunctionPlot.Render(functions, from, to, 21, 11, low, high);

    [Fact]
    public void ALineRisesFromBottomLeftToTopRight()
    {
        var lines = Plot(["x"], -10, 10, -10, 10);

        Assert.Equal('*', lines[10][0]);
        Assert.Equal('*', lines[0][20]);
        Assert.Equal('*', lines[5][10]);
    }

    [Fact]
    public void AxesCrossAtTheOriginWhenItIsInRange()
    {
        var lines = Plot(["5"], -10, 10, -10, 10);

        Assert.Equal('+', lines[5][10]);
        Assert.Equal('|', lines[0][10]);
        Assert.Equal('-', lines[5][0]);
    }

    [Fact]
    public void NoAxisIsDrawnWhenZeroIsOutOfRange()
    {
        var lines = Plot(["x + 100"], 1, 5, 99, 106);

        Assert.DoesNotContain(lines.Take(11), line => line.Contains('-') || line.Contains('|'));
    }

    [Fact]
    public void TheFooterGivesTheRangesAndALegend()
    {
        var lines = Plot(["x^2", "2*x"], -2, 2);

        Assert.Equal("x from -2 to 2, y from -4 to 4", lines[11]);
        Assert.Equal(["* x^2", "o 2*x"], lines.Skip(12));
    }

    [Fact]
    public void YRangeFitsTheDataByDefaultAndPadsAConstant()
    {
        Assert.Contains("y from 0 to 4", Plot(["x^2"], -2, 2)[11]);
        Assert.Contains("y from 4 to 6", Plot(["5"], -2, 2)[11]);
    }

    [Fact]
    public void PointsOutsideTheChosenYRangeAreClipped()
    {
        var lines = Plot(["x^2"], -10, 10, 0, 10).Take(11).ToList();

        Assert.DoesNotContain(lines, line => line[0] == '*');
        Assert.Equal('*', lines[10][10]);
    }

    [Fact]
    public void PointsThatCannotBeEvaluatedLeaveGaps()
    {
        var lines = FunctionPlot.Render(["sqrt(x)"], -4, 4, 21, 11, null, null).Take(11);

        Assert.All(lines, line => Assert.DoesNotContain('*', line.PadRight(21)[..10]));
        Assert.Contains(lines, line => line.Contains('*'));
    }

    [Fact]
    public void AFunctionThatNeverEvaluatesIsRefused() =>
        Assert.Throws<ArgumentException>(() => Plot(["sqrt(x)"], -4, -1));

    [Theory]
    [InlineData(0, 1.0, 2.0)]
    [InlineData(1, 2.0, 1.0)]
    [InlineData(1, 1.0, 1.0)]
    public void BadFunctionCountsAndRangesAreRefused(int functions, double from, double to) =>
        Assert.Throws<ArgumentException>(() => Plot([.. Enumerable.Repeat("x", functions)], from, to));

    [Fact]
    public void TooManyFunctionsAreRefused() =>
        Assert.Throws<ArgumentException>(() => Plot([.. Enumerable.Repeat("x", FunctionPlot.MostFunctions + 1)]));

    [Fact]
    public void AnEmptyYRangeIsRefused() => Assert.Throws<ArgumentException>(() => Plot(["x"], -1, 1, 3, 3));

    [Theory]
    [InlineData(9, 20)]
    [InlineData(20, 201)]
    public void SizesOutOfRangeAreRefused(int width, int height) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FunctionPlot.Render(["x"], 0, 1, width, height, null, null));
}
