using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class DensityPlotTests
{
    [Fact]
    public void EmptyCellsAreBlankAndTheBusiestIsDarkest()
    {
        var lines = DensityPlot.Render(new int[,] { { 0, 1, 10 }, { 0, 0, 0 } });

        Assert.Equal([" .@", string.Empty], lines);
    }

    [Fact]
    public void ShadesGrowWithTheCount()
    {
        var line = DensityPlot.Render(new int[,] { { 1, 20, 40, 60, 80, 100 } })[0];

        Assert.Equal(".:+*#@", line);
    }

    [Fact]
    public void AnAllEmptyGridDrawsBlankLines() => Assert.Equal([string.Empty, string.Empty], DensityPlot.Render(new int[2, 4]));

    [Fact]
    public void TrailingSpacesAreTrimmed() => Assert.Equal("#", DensityPlot.Render(new int[,] { { 5, 0, 0 } })[0]);
}
