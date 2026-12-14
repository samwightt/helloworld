using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class TextChartTests
{
    private static IReadOnlyList<DataPoint> Points(params double[] values) => values.Select((v, i) => new DataPoint($"p{i + 1}", v)).ToList();

    [Fact]
    public void BarsScaleToTheLargestValue() =>
        Assert.Equal("p1 | ##### 5\np2 | ########## 10\np3 |  0", TextChart.Bars(Points(5, 10, 0), 10, '#'));

    [Fact]
    public void ASmallNonZeroValueStillShowsOneColumn() =>
        Assert.Contains("p1 | # 0.01", TextChart.Bars(Points(0.01, 100), 10, '#'));

    [Fact]
    public void LabelsLineUpAndTheFillIsChosen() =>
        Assert.Equal("a    | ** 1\nlong | ** 1", TextChart.Bars([new DataPoint("a", 1), new DataPoint("long", 1)], 2, '*'));

    [Fact]
    public void AllZerosDrawNoBars() => Assert.Equal("p1 |  0\np2 |  0", TextChart.Bars(Points(0, 0), 5, '#'));

    [Fact]
    public void ValuesShowWithAtMostTwoDecimals() => Assert.Contains("| ## 1.23", TextChart.Bars(Points(1.2345), 2, '#'));

    [Fact]
    public void SparklineUsesEightLevels()
    {
        Assert.Equal("▁▂▃▄▅▆▇█", TextChart.Sparkline(Points(0, 1, 2, 3, 4, 5, 6, 7)));
        Assert.Equal("▁▁", TextChart.Sparkline(Points(0, 0)));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => TextChart.Bars(null!, 5, '#'));
        Assert.Throws<ArgumentNullException>(() => TextChart.Sparkline(null!));
        Assert.Throws<ArgumentException>(() => TextChart.Bars([], 5, '#'));
        Assert.Throws<ArgumentException>(() => TextChart.Sparkline([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextChart.Bars(Points(1), 0, '#'));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextChart.Bars(Points(1), 201, '#'));
    }
}
