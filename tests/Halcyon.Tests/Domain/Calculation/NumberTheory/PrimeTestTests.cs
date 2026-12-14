using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class PrimeTestTests
{
    [Fact]
    public void AgreesWithTrialDivisionBelowTenThousand()
    {
        for (var number = 0; number < 10_000; number++)
        {
            var expected = number >= 2 && Enumerable.Range(2, Math.Max(0, (int)Math.Sqrt(number) - 1)).All(divisor => number % divisor != 0);

            Assert.Equal(expected, PrimeTest.IsPrime(number));
        }
    }

    [Theory]
    [InlineData("2305843009213693951", true)]
    [InlineData("1000000007", true)]
    [InlineData("561", false)]
    [InlineData("41041", false)]
    [InlineData("3215031751", false)]
    [InlineData("3825123056546413051", false)]
    [InlineData("318665857834031151167461", false)]
    [InlineData("3317044064679887385961979", false)]
    public void KnownPrimesAndFamousPseudoprimes(string text, bool prime) => Assert.Equal(prime, PrimeTest.IsPrime(BigInteger.Parse(text)));

    [Fact]
    public void SmallFactorFindsTheSmallestDivisor()
    {
        Assert.Equal(3, PrimeTest.SmallFactor(561));
        Assert.Equal(151, PrimeTest.SmallFactor(3215031751));
        Assert.Null(PrimeTest.SmallFactor(97));
        Assert.Null(PrimeTest.SmallFactor(1));
    }

    [Fact]
    public void NextAndPreviousSkipOverCompositesAndEdges()
    {
        Assert.Equal(101, (int)PrimeTest.Next(97));
        Assert.Equal(2, (int)PrimeTest.Next(0));
        Assert.Equal(89, (int)PrimeTest.Previous(97)!.Value);
        Assert.Equal(2, (int)PrimeTest.Previous(3)!.Value);
        Assert.Null(PrimeTest.Previous(2));
        Assert.Equal(BigInteger.Parse("2305843009213693967"), PrimeTest.Next(BigInteger.Parse("2305843009213693951")));
    }

    [Fact]
    public void OutOfRangeNumbersAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PrimeTest.IsPrime(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PrimeTest.IsPrime(PrimeTest.Most + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PrimeTest.Previous(-5));
    }

    [Fact]
    public void NextBeyondTheRangeIsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => PrimeTest.Next(PrimeTest.Most));
}
