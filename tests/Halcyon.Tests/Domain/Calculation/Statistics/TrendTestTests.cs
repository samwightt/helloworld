using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class TrendTestTests
{
    [Fact]
    public void ARisingSeriesHasAPerfectTau()
    {
        var result = TrendTest.Of([1, 2, 3, 4, 5, 6, 7, 8]);

        Assert.Equal(28, result.S);
        Assert.Equal(1, result.Tau, 9);
        Assert.True(result.PValue < 0.01);
        Assert.Equal(1, result.Slope, 9);
    }

    [Fact]
    public void AFallingSeriesHasNegativeStatistics()
    {
        var result = TrendTest.Of([10, 8, 6, 4, 2, 0, -2]);

        Assert.Equal(-1, result.Tau, 9);
        Assert.True(result.Z < 0);
        Assert.Equal(-2, result.Slope, 9);
    }

    [Fact]
    public void ARandomishSeriesHasNoTrend()
    {
        var result = TrendTest.Of([5, 2, 8, 3, 7, 4, 6, 1, 9, 5, 3, 7]);

        Assert.True(result.PValue > 0.3);
    }

    [Fact]
    public void ASingleOutlierBarelyMovesSensSlope()
    {
        var clean = TrendTest.Of([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
        var dirty = TrendTest.Of([1, 2, 3, 4, 5, 6, 7, 8, 9, 100]);

        Assert.Equal(clean.Slope, dirty.Slope, 9);
    }

    [Fact]
    public void ASeriesWithAllTiesHasNoTrend()
    {
        var result = TrendTest.Of([4, 4, 4, 4, 4]);

        Assert.Equal(0, result.S);
        Assert.Equal(1, result.PValue, 9);
    }

    [Fact]
    public void MatchesAKnownSmallExample()
    {
        // 5 values 1 3 2 4 5: S = 8, variance 5*4*15/18 = 16.667, z = 7 / sqrt(16.667)
        var result = TrendTest.Of([1, 3, 2, 4, 5]);

        Assert.Equal(8, result.S);
        Assert.Equal(7 / Math.Sqrt(300.0 / 18), result.Z, 9);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5001)]
    public void BadLengthsAreRefused(int count) => Assert.Throws<ArgumentException>(() => TrendTest.Of(new double[count]));
}
