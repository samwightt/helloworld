using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class OutlierDetectorTests
{
    private static readonly double[] Series = [10, 11, 9, 10, 12, 10, 11, 9, 10, 50];

    [Theory]
    [InlineData((int)OutlierMethod.Tukey)]
    [InlineData((int)OutlierMethod.Mad)]
    public void ItFindsTheObviousOutlier(int methodNumber)
    {
        var method = (OutlierMethod)methodNumber;
        var found = OutlierDetector.Find(Series, method, OutlierDetector.DefaultThreshold(method));

        Assert.Equal([9], found.Select(o => o.Index));
        Assert.Equal(50, found[0].Value);
    }

    [Fact]
    public void ALargeOutlierCanHideFromZScoreInAShortSeries() =>
        Assert.Empty(OutlierDetector.Find(Series, OutlierMethod.ZScore, 3));

    [Fact]
    public void ZScoreFindsOutliersInALongerSeries()
    {
        var series = Enumerable.Range(0, 40).Select(i => 10.0 + (i % 3)).Append(60).ToList();

        Assert.Equal([40], OutlierDetector.Find(series, OutlierMethod.ZScore, 3).Select(o => o.Index));
    }

    [Fact]
    public void LowOutliersHaveNegativeScores() =>
        Assert.True(OutlierDetector.Find([10, 11, 9, 10, 12, 10, -40], OutlierMethod.Tukey, 1.5)[0].Score < 0);

    [Fact]
    public void AHigherThresholdFindsFewer()
    {
        Assert.NotEmpty(OutlierDetector.Find(Series, OutlierMethod.Tukey, 1.5));
        Assert.Empty(OutlierDetector.Find(Series, OutlierMethod.Tukey, 100));
    }

    [Fact]
    public void AFlatSeriesWithOneDeviantStillFlagsIt() =>
        Assert.Equal([4], OutlierDetector.Find([5, 5, 5, 5, 9, 5], OutlierMethod.Mad, 3.5).Select(o => o.Index));

    [Fact]
    public void QuantilesInterpolate()
    {
        Assert.Equal(2.5, OutlierDetector.Quantile([1, 2, 3, 4], 0.5));
        Assert.Equal(1.75, OutlierDetector.Quantile([1, 2, 3, 4], 0.25));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => OutlierDetector.Find([1, 2, 3], OutlierMethod.Tukey, 1.5));
        Assert.Throws<ArgumentException>(() => OutlierDetector.Find(Series, OutlierMethod.Tukey, 0));
    }
}
