using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class StirlingNumbersTests
{
    private static long[] Longs(IReadOnlyList<BigInteger> row) => [.. row.Select(value => (long)value)];

    [Fact]
    public void SecondKindRowFive() => Assert.Equal([0, 1, 15, 25, 10, 1], Longs(StirlingNumbers.SecondKind(5)));

    [Fact]
    public void FirstKindRowFive() => Assert.Equal([0, 24, 50, 35, 10, 1], Longs(StirlingNumbers.FirstKind(5)));

    [Fact]
    public void RowZeroIsJustOne()
    {
        Assert.Equal([1L], Longs(StirlingNumbers.SecondKind(0)));
        Assert.Equal([1L], Longs(StirlingNumbers.FirstKind(0)));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(5, 52)]
    [InlineData(10, 115975)]
    [InlineData(15, 1382958545)]
    public void BellNumbers(int n, long expected) => Assert.Equal((BigInteger)expected, StirlingNumbers.Bell(n));

    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    public void FirstKindRowsSumToFactorial(int n)
    {
        var factorial = Enumerable.Range(1, n).Aggregate(BigInteger.One, (a, b) => a * b);
        Assert.Equal(factorial, StirlingNumbers.FirstKind(n).Aggregate(BigInteger.Zero, (a, b) => a + b));
    }

    [Fact]
    public void SecondKindHasTheClosedFormForTwoGroups() => Assert.Equal(BigInteger.Pow(2, 29) - 1, StirlingNumbers.SecondKind(30)[2]);

    [Fact]
    public void BigRowsAreExact() => Assert.True(StirlingNumbers.Bell(200) > BigInteger.Pow(10, 200));

    [Theory]
    [InlineData(-1)]
    [InlineData(201)]
    public void OutOfRangeRowsAreRefused(int n)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StirlingNumbers.SecondKind(n));
        Assert.Throws<ArgumentOutOfRangeException>(() => StirlingNumbers.FirstKind(n));
        Assert.Throws<ArgumentOutOfRangeException>(() => StirlingNumbers.Bell(n));
    }
}
