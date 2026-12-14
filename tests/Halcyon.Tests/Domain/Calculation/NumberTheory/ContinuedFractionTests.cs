using System.Numerics;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class ContinuedFractionTests
{
    private static BigInteger[] Terms(string text) => [.. ContinuedFraction.Expand(Fraction.Parse(text))];

    [Fact]
    public void ARationalExpandsToItsEuclideanQuotients() => Assert.Equal([4, 2, 6, 7], Terms("415/93"));

    [Fact]
    public void AnIntegerIsASingleTerm() => Assert.Equal([5], Terms("5"));

    [Fact]
    public void NegativesUseAFlooredFirstTerm() => Assert.Equal([-4, 2], Terms("-7/2"));

    [Theory]
    [InlineData("415/93")]
    [InlineData("-7/2")]
    [InlineData("0.125")]
    [InlineData("1000/7")]
    public void TheLastConvergentIsTheOriginalValue(string text)
    {
        var value = Fraction.Parse(text);
        Assert.Equal(value, ContinuedFraction.Convergents(ContinuedFraction.Expand(value))[^1]);
    }

    [Fact]
    public void ConvergentsOfPiAreTheFamousApproximations() =>
        Assert.Equal([new Fraction(3, 1), new Fraction(22, 7), new Fraction(333, 106), new Fraction(355, 113)], ContinuedFraction.Convergents([3, 7, 15, 1]));

    [Theory]
    [InlineData(2, 1, new[] { 2 })]
    [InlineData(3, 1, new[] { 1, 2 })]
    [InlineData(7, 2, new[] { 1, 1, 1, 4 })]
    [InlineData(13, 3, new[] { 1, 1, 1, 1, 6 })]
    [InlineData(23, 4, new[] { 1, 3, 1, 8 })]
    public void SquareRootsRepeat(int n, int leading, int[] period)
    {
        var (head, repeat) = ContinuedFraction.SquareRoot(n);
        Assert.Equal(leading, head);
        Assert.Equal(period.Select(x => (BigInteger)x), repeat);
    }

    [Fact]
    public void PerfectSquaresHaveNoPeriod() => Assert.Empty(ContinuedFraction.SquareRoot(49).Period);

    [Fact]
    public void ZeroIsNotAcceptedAsARoot() => Assert.Throws<ArgumentOutOfRangeException>(() => ContinuedFraction.SquareRoot(0));
}
