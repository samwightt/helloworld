using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class ConversionTestTests
{
    private static ConversionResult Compare(long sa, long na, long sb, long nb) => ConversionTest.Compare(sa, na, sb, nb, 20000, new Random(1));

    [Fact]
    public void AMarginalDifferenceIsJustSignificant()
    {
        var result = Compare(120, 1000, 150, 1000);

        Assert.Equal(0.12, result.RateA, 9);
        Assert.Equal(0.15, result.RateB, 9);
        Assert.Equal(0.25, result.Lift, 9);
        Assert.Equal(1.963, result.Z, 3);
        Assert.Equal(0.0496, result.PValue, 4);
        Assert.InRange(result.LowDifference, 0, 0.001);
        Assert.InRange(result.HighDifference, 0.059, 0.061);
        Assert.InRange(result.ChanceBBeatsA, 0.96, 0.99);
    }

    [Fact]
    public void IdenticalGroupsShowNoDifference()
    {
        var result = Compare(50, 500, 50, 500);

        Assert.Equal(0, result.Z, 9);
        Assert.Equal(1, result.PValue, 6);
        Assert.Equal(0, result.Lift, 9);
        Assert.InRange(result.ChanceBBeatsA, 0.45, 0.55);
    }

    [Fact]
    public void SwappingTheGroupsMirrorsTheResult()
    {
        var forward = Compare(120, 1000, 150, 1000);
        var backward = Compare(150, 1000, 120, 1000);

        Assert.Equal(-forward.Z, backward.Z, 9);
        Assert.Equal(forward.PValue, backward.PValue, 9);
        Assert.Equal(-forward.HighDifference, backward.LowDifference, 9);
        Assert.InRange(backward.ChanceBBeatsA, 0.01, 0.04);
    }

    [Fact]
    public void ALargeDifferenceIsOverwhelming()
    {
        var result = Compare(100, 1000, 300, 1000);

        Assert.True(result.PValue < 1e-10);
        Assert.Equal(1, result.ChanceBBeatsA, 3);
    }

    [Fact]
    public void ZeroRatesAreHandled()
    {
        Assert.Equal(0, Compare(0, 100, 0, 100).Z);
        Assert.Equal(0, Compare(0, 100, 0, 100).Lift);
        Assert.True(double.IsPositiveInfinity(Compare(0, 100, 5, 100).Lift));
    }

    [Fact]
    public void TheSameSeedGivesTheSameBayesianChance() =>
        Assert.Equal(ConversionTest.Compare(10, 100, 12, 100, 1000, new Random(5)).ChanceBBeatsA, ConversionTest.Compare(10, 100, 12, 100, 1000, new Random(5)).ChanceBBeatsA);

    [Fact]
    public void BadCountsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Compare(1, 0, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Compare(11, 10, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Compare(-1, 10, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConversionTest.Compare(1, 10, 1, 10, 99, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConversionTest.Compare(1, 10, 1, 10, 1_000_001, new Random()));
    }
}
