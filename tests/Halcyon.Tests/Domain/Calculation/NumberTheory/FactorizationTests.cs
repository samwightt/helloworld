using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class FactorizationTests
{
    [Theory]
    [InlineData(2, "2")]
    [InlineData(12, "2^2 * 3")]
    [InlineData(360, "2^3 * 3^2 * 5")]
    [InlineData(97, "97")]
    [InlineData(1001, "7 * 11 * 13")]
    [InlineData(1_000_000_007, "1000000007")]
    [InlineData(999_999_999_999, "3^3 * 7 * 11 * 13 * 37 * 101 * 9901")]
    public void NumbersSplitIntoPrimePowers(long number, string expected) =>
        Assert.Equal(expected, Factorization.Format(Factorization.Factor(number), ascii: true));

    [Fact]
    public void TheUnicodeFormatUsesTheMultiplicationSign() =>
        Assert.Equal("2^2 × 3", Factorization.Format(Factorization.Factor(12), ascii: false));

    [Fact]
    public void TheFactorsMultiplyBackToTheNumber()
    {
        foreach (var number in new long[] { 2, 3, 4, 100, 5040, 65537, 123456789 })
        {
            Assert.Equal(number, Factorization.Factor(number).Aggregate(1L, (product, f) => product * (long)Math.Pow(f.Prime, f.Exponent)));
        }
    }

    [Fact]
    public void DivisorsAreListedInOrder() =>
        Assert.Equal([1L, 2, 3, 4, 6, 12], Factorization.Divisors(Factorization.Factor(12)));

    [Fact]
    public void APrimeHasTwoDivisors() => Assert.Equal([1L, 13], Factorization.Divisors(Factorization.Factor(13)));

    [Theory]
    [InlineData(2, 1)]
    [InlineData(9, 6)]
    [InlineData(12, 4)]
    [InlineData(97, 96)]
    [InlineData(360, 96)]
    public void TheTotientCountsTheCoprimes(long number, long expected) =>
        Assert.Equal(expected, Factorization.Totient(Factorization.Factor(number)));

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(1_000_000_000_001)]
    public void NumbersOutOfRangeAreRejected(long number) => Assert.Throws<ArgumentOutOfRangeException>(() => Factorization.Factor(number));
}
