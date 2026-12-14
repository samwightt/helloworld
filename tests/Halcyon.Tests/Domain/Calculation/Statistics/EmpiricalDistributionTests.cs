using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class EmpiricalDistributionTests
{
    private static EmpiricalDistribution OneToFive => EmpiricalDistribution.Of([5, 1, 3, 2, 4]);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(0.5, 3)]
    [InlineData(0.25, 2)]
    [InlineData(0.875, 4.5)]
    [InlineData(1, 5)]
    public void QuantilesInterpolate(double share, double expected) => Assert.Equal(expected, OneToFive.Quantile(share), 9);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 0.5)]
    [InlineData(3.5, 0.6)]
    [InlineData(1, 0.1)]
    [InlineData(5, 0.9)]
    [InlineData(99, 1)]
    public void RanksCountTiesAsHalf(double value, double expected) => Assert.Equal(expected, OneToFive.Rank(value), 9);

    [Fact]
    public void DuplicatesShareTheirRank() => Assert.Equal(2.5 / 6, EmpiricalDistribution.Of([1, 2, 2, 2, 3, 3]).Rank(2), 9);

    [Fact]
    public void RankIsMonotone()
    {
        var distribution = EmpiricalDistribution.Of([4, 8, 8, 15, 16, 23, 42]);

        Assert.Equal(0, distribution.Rank(distribution.Minimum - 1));
        Assert.True(Enumerable.Range(0, 50).Select(i => distribution.Rank(i)).Zip(Enumerable.Range(1, 49).Select(i => distribution.Rank(i))).All(p => p.First <= p.Second));
    }

    [Fact]
    public void ItExposesItsExtremes()
    {
        Assert.Equal(1, OneToFive.Minimum);
        Assert.Equal(5, OneToFive.Maximum);
        Assert.Equal(5, OneToFive.Count);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => EmpiricalDistribution.Of([]));
        Assert.Throws<ArgumentException>(() => EmpiricalDistribution.Of([1, double.NaN]));
        Assert.Throws<ArgumentOutOfRangeException>(() => OneToFive.Quantile(1.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => OneToFive.Quantile(double.NaN));
        Assert.Throws<ArgumentException>(() => OneToFive.Rank(double.PositiveInfinity));
    }
}
