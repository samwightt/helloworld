using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class ZeckendorfTests
{
    [Theory]
    [InlineData(1, new[] { 1 })]
    [InlineData(4, new[] { 3, 1 })]
    [InlineData(17, new[] { 13, 3, 1 })]
    [InlineData(100, new[] { 89, 8, 3 })]
    [InlineData(89, new[] { 89 })]
    public void KnownRepresentations(int number, int[] expected) => Assert.Equal(expected.Select(x => (BigInteger)x), Zeckendorf.Terms(number));

    [Fact]
    public void TermsSumToTheNumberAndAreNeverConsecutiveFibonacciNumbers()
    {
        var fibonacci = new List<BigInteger> { 1, 2 };
        while (fibonacci.Count < 40)
        {
            fibonacci.Add(fibonacci[^1] + fibonacci[^2]);
        }

        for (var number = 1; number <= 2000; number++)
        {
            var terms = Zeckendorf.Terms(number);
            Assert.Equal(number, (int)terms.Aggregate(BigInteger.Zero, (a, b) => a + b));
            var indexes = terms.Select(t => fibonacci.IndexOf(t)).ToList();
            Assert.DoesNotContain(-1, indexes);
            Assert.All(indexes.Zip(indexes.Skip(1)), pair => Assert.True(pair.First - pair.Second >= 2));
        }
    }

    [Theory]
    [InlineData(100, "1000010100")]
    [InlineData(1, "1")]
    [InlineData(4, "101")]
    public void DigitsHaveNoAdjacentOnes(int number, string expected) => Assert.Equal(expected, Zeckendorf.Digits(number));

    [Fact]
    public void BigNumbersAreSupported() => Assert.Equal(BigInteger.Pow(10, 100), Zeckendorf.Terms(BigInteger.Pow(10, 100)).Aggregate(BigInteger.Zero, (a, b) => a + b));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void NonPositiveNumbersAreRefused(int number) => Assert.Throws<ArgumentOutOfRangeException>(() => Zeckendorf.Terms(number));

    [Fact]
    public void TooManyDigitsAreRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Zeckendorf.Terms(BigInteger.Pow(10, Zeckendorf.MostDigits)));
}
