using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class EuclidTests
{
    [Theory]
    [InlineData(240, 46, 2, 5520)]
    [InlineData(12, 18, 6, 36)]
    [InlineData(7, 13, 1, 91)]
    [InlineData(9, 9, 9, 9)]
    public void GcdAndLcmAgreeWithKnownValues(int a, int b, int gcd, int lcm)
    {
        Assert.Equal(gcd, (int)Euclid.Gcd(a, b));
        Assert.Equal(lcm, (int)Euclid.Lcm(a, b));
    }

    [Fact]
    public void StepsWalkDownToAZeroRemainder()
    {
        var steps = Euclid.Steps(46, 240);

        Assert.Equal(new Euclid.Step(240, 46, 5, 10), steps[0]);
        Assert.Equal(new Euclid.Step(4, 2, 2, 0), steps[^1]);
        Assert.Equal(5, steps.Count);
    }

    [Theory]
    [InlineData(240, 46)]
    [InlineData(46, 240)]
    [InlineData(17, 5)]
    [InlineData(100, 100)]
    public void BezoutCoefficientsSatisfyTheIdentity(int a, int b)
    {
        var (gcd, x, y) = Euclid.Bezout(a, b);

        Assert.Equal(gcd, (a * x) + (b * y));
        Assert.Equal(Euclid.Gcd(a, b), gcd);
    }

    [Fact]
    public void BigNumbersWork() =>
        Assert.Equal(BigInteger.Pow(10, 30), Euclid.Gcd(BigInteger.Pow(10, 30), BigInteger.Pow(10, 40)));

    [Fact]
    public void NonPositiveNumbersAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Euclid.Gcd(0, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Euclid.Steps(5, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Euclid.Bezout(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Euclid.Lcm(-1, 1));
    }
}
