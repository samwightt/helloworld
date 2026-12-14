using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class DistributionsTests
{
    [Theory]
    [InlineData(0, 1.0)]
    [InlineData(1, 0.157299207)]
    [InlineData(2, 0.004677735)]
    [InlineData(-1, 1.842700793)]
    public void ErfcMatchesKnownValues(double x, double expected) => Assert.Equal(expected, Distributions.Erfc(x), 6);

    [Theory]
    [InlineData(0, 0.5)]
    [InlineData(1.959964, 0.975)]
    [InlineData(-1, 0.158655254)]
    public void NormalCdfMatchesKnownValues(double z, double expected) => Assert.Equal(expected, Distributions.NormalCdf(z), 6);

    [Theory]
    [InlineData(0.5, 0)]
    [InlineData(0.975, 1.959964)]
    [InlineData(0.8, 0.841621)]
    [InlineData(0.9, 1.281552)]
    [InlineData(0.001, -3.090232)]
    [InlineData(0.999999, 4.753424)]
    public void NormalQuantileMatchesKnownValues(double p, double expected) => Assert.Equal(expected, Distributions.NormalQuantile(p), 5);

    [Theory]
    [InlineData(0.01)]
    [InlineData(0.3)]
    [InlineData(0.7)]
    [InlineData(0.99)]
    public void NormalQuantileInvertsTheCdf(double p) => Assert.Equal(p, Distributions.NormalCdf(Distributions.NormalQuantile(p)), 6);

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-0.5)]
    public void NormalQuantileRefusesProbabilitiesOutsideTheOpenInterval(double p) => Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.NormalQuantile(p));

    [Fact]
    public void NormalDrawsHaveMeanZeroAndUnitSpread()
    {
        var random = new Random(1);
        var draws = Enumerable.Range(0, 20000).Select(_ => Distributions.Normal(random)).ToList();

        Assert.InRange(draws.Average(), -0.05, 0.05);
        Assert.InRange(Math.Sqrt(draws.Average(x => x * x)), 0.95, 1.05);
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(3.0)]
    [InlineData(50.0)]
    public void GammaDrawsHaveMeanEqualToTheShape(double shape)
    {
        var random = new Random(2);

        Assert.InRange(Enumerable.Range(0, 20000).Select(_ => Distributions.Gamma(shape, random)).Average() / shape, 0.95, 1.05);
    }

    [Fact]
    public void BetaDrawsStayInRangeWithTheRightMean()
    {
        var random = new Random(3);
        var draws = Enumerable.Range(0, 20000).Select(_ => Distributions.Beta(3, 7, random)).ToList();

        Assert.All(draws, draw => Assert.InRange(draw, 0, 1));
        Assert.InRange(draws.Average(), 0.28, 0.32);
    }

    [Fact]
    public void GammaRefusesShapesBelowOne() => Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.Gamma(0.5, new Random()));
}
