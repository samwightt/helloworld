using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class BootstrapEstimateTests
{
    private static readonly double[] Sample = [4.1, 5.2, 6.3, 5.5, 4.8, 5.9, 6.1, 5.0, 4.4, 5.7];

    private static BootstrapEstimate Run(BootstrapStatistic statistic = BootstrapStatistic.Mean, int resamples = 2000, double level = 0.95, int seed = 1) =>
        BootstrapEstimate.Of(Sample, statistic, resamples, level, new Random(seed));

    [Fact]
    public void TheObservedStatisticIsTheSamples() => Assert.Equal(5.3, Run().Observed, 9);

    [Fact]
    public void TheIntervalBracketsTheMean()
    {
        var estimate = Run();

        Assert.True(estimate.Low < 5.3 && 5.3 < estimate.High);
        Assert.InRange(estimate.StandardError, 0.15, 0.35);
    }

    [Fact]
    public void ItIsDeterministicForASeed()
    {
        Assert.Equal(Run(seed: 7).Low, Run(seed: 7).Low);
        Assert.NotEqual(Run(seed: 7).Low, Run(seed: 8).Low);
    }

    [Fact]
    public void ALowerLevelGivesANarrowerInterval()
    {
        var wide = Run(level: 0.99);
        var narrow = Run(level: 0.6);

        Assert.True(narrow.High - narrow.Low < wide.High - wide.Low);
    }

    [Theory]
    [InlineData((int)BootstrapStatistic.Median, 5.35)]
    [InlineData((int)BootstrapStatistic.StandardDeviation, 0.7)]
    public void OtherStatisticsAreMeasured(int statistic, double approx) => Assert.InRange(Run((BootstrapStatistic)statistic).Observed, approx - 0.1, approx + 0.1);

    [Fact]
    public void ResamplesAreSortedAndHistogramCountsAllOfThem()
    {
        var estimate = Run();

        Assert.Equal(estimate.Resampled.Order(), estimate.Resampled);
        Assert.Equal(2000, estimate.Histogram(8).Sum(bin => bin.Count));
    }

    [Fact]
    public void ASampleOfEqualValuesHasNoSpread()
    {
        var estimate = BootstrapEstimate.Of([3, 3, 3, 3], BootstrapStatistic.Mean, 100, 0.95, new Random(1));

        Assert.Equal(0, estimate.StandardError);
        Assert.Equal(100, estimate.Histogram(4)[0].Count);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => BootstrapEstimate.Of([1, 2], BootstrapStatistic.Mean, 1000, 0.95, new Random(1)));
        Assert.Throws<ArgumentException>(() => BootstrapEstimate.Of(Sample, BootstrapStatistic.Mean, 10, 0.95, new Random(1)));
        Assert.Throws<ArgumentException>(() => BootstrapEstimate.Of(Sample, BootstrapStatistic.Mean, 1000, 1, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Run().Histogram(0));
    }
}
