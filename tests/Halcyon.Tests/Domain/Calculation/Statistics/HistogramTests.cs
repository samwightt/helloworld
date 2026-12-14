using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class HistogramTests
{
    [Fact]
    public void ItCountsIntoEqualBins()
    {
        var bins = Histogram.Of([1, 1, 2, 3, 3, 3], 3);

        Assert.Equal([2, 1, 3], bins.Select(b => b.Count));
        Assert.Equal(1, bins[0].Low);
        Assert.Equal(3, bins[^1].High);
    }

    [Fact]
    public void TheMaximumLandsInTheLastBin() => Assert.Equal(1, Histogram.Of([0, 10], 2)[1].Count);

    [Fact]
    public void EveryValueIsCounted() => Assert.Equal(500, Histogram.Of(Enumerable.Range(0, 500).Select(i => Math.Sin(i) * 7).ToList()).Sum(b => b.Count));

    [Fact]
    public void EqualValuesShareOneBin()
    {
        var bins = Histogram.Of([4, 4, 4], 3);

        Assert.Equal([3, 0, 0], bins.Select(b => b.Count));
    }

    [Fact]
    public void TheSuggestedCountGrowsWithTheData()
    {
        var small = Enumerable.Range(0, 30).Select(i => (double)(i * 7 % 13)).ToList();
        var large = Enumerable.Range(0, 3000).Select(i => (double)(i * 7 % 13)).ToList();

        Assert.True(Histogram.SuggestBins(large) >= Histogram.SuggestBins(small));
        Assert.InRange(Histogram.SuggestBins(small), 1, 60);
    }

    [Fact]
    public void SturgesIsUsedWhenTheQuartilesCoincide() => Assert.Equal(5, Histogram.SuggestBins([1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 5]));

    [Theory]
    [InlineData(0)]
    [InlineData(201)]
    public void BadBinCountsAreRefused(int bins) => Assert.Throws<ArgumentException>(() => Histogram.Of([1, 2], bins));

    [Fact]
    public void AnEmptySeriesIsRefused() => Assert.Throws<ArgumentException>(() => Histogram.Of([]));
}
