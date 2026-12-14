using System.Numerics;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class EgyptianFractionTests
{
    [Fact]
    public void FourThirteenths() => Assert.Equal([4, 18, 468], EgyptianFraction.Decompose(new Fraction(4, 13)).Denominators.Select(d => (int)d));

    [Fact]
    public void ImproperFractionsSplitOffTheWholePart()
    {
        var (whole, denominators, truncated) = EgyptianFraction.Decompose(new Fraction(7, 3));
        Assert.Equal(2, whole);
        Assert.Equal([(BigInteger)3], denominators);
        Assert.False(truncated);
    }

    [Theory]
    [InlineData("5/6")]
    [InlineData("6/7")]
    [InlineData("5/121")]
    [InlineData("0.75")]
    public void TheUnitFractionsAddBackUp(string text)
    {
        var value = Fraction.Parse(text);
        var (whole, denominators, _) = EgyptianFraction.Decompose(value);
        var sum = denominators.Aggregate(new Fraction(whole, 1), (total, d) => total + new Fraction(1, d));
        Assert.Equal(value, sum);
        Assert.Equal(denominators.Distinct().Count(), denominators.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveValuesAreRefused(int numerator) => Assert.Throws<ArgumentOutOfRangeException>(() => EgyptianFraction.Decompose(new Fraction(numerator, 2)));
}
