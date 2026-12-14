using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class QuantilesTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(0.5, 2.5)]
    [InlineData(0.25, 1.75)]
    [InlineData(1, 4)]
    public void ItInterpolatesBetweenRanks(double fraction, double expected) => Assert.Equal(expected, Quantiles.Of([1, 2, 3, 4], fraction), 9);

    [Fact]
    public void ASingleValueIsEveryQuantile() => Assert.Equal(7, Quantiles.Of([7], 0.9));

    [Fact]
    public void TheMedianSortsItsInput()
    {
        Assert.Equal(3, Quantiles.Median([5, 1, 3]));
        Assert.Equal(2.5, Quantiles.Median([4, 1, 3, 2]));
    }

    [Fact]
    public void TheInterquartileRangeIsTheMiddleHalfsSpread() => Assert.Equal(2, Quantiles.InterquartileRange([1, 2, 3, 4, 5]));
}
