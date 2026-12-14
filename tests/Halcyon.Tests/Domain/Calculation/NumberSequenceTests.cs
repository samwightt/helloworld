using System.Numerics;
using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class NumberSequenceTests
{
    private static string Text(SequenceKind kind, int count, long start = 0) => string.Join(' ', NumberSequence.Terms(kind, count, start));

    [Theory]
    [InlineData("Fibonacci", 10, "0 1 1 2 3 5 8 13 21 34")]
    [InlineData("Lucas", 6, "2 1 3 4 7 11")]
    [InlineData("Primes", 10, "2 3 5 7 11 13 17 19 23 29")]
    [InlineData("Triangular", 5, "1 3 6 10 15")]
    [InlineData("Squares", 5, "1 4 9 16 25")]
    [InlineData("Factorial", 7, "1 1 2 6 24 120 720")]
    [InlineData("Catalan", 8, "1 1 2 5 14 42 132 429")]
    public void Terms_ListTheSequence(string kind, int count, string expected) =>
        Assert.Equal(expected, Text(Enum.Parse<SequenceKind>(kind), count));

    [Fact]
    public void Terms_CanSkipTheFirstOnes() => Assert.Equal("5 8 13", Text(SequenceKind.Fibonacci, 3, 5));

    [Fact]
    public void Terms_KeepHugeValuesExact() =>
        Assert.Equal(BigInteger.Parse("354224848179261915075"), NumberSequence.Terms(SequenceKind.Fibonacci, 1, 100)[0]);

    [Fact]
    public void Collatz_FollowsTheChainDownToOne() => Assert.Equal("6 3 10 5 16 8 4 2 1", Text(SequenceKind.Collatz, 100, 6));

    [Fact]
    public void Collatz_StopsAtTheCount() => Assert.Equal("27 82 41", Text(SequenceKind.Collatz, 3, 27));

    [Fact]
    public void Collatz_OfOneIsJustOne() => Assert.Equal("1", Text(SequenceKind.Collatz, 5, 1));

    [Theory]
    [InlineData("Fibonacci", 0, 0)]
    [InlineData("Fibonacci", 501, 0)]
    [InlineData("Fibonacci", 5, -1)]
    [InlineData("Fibonacci", 5, 2001)]
    [InlineData("Collatz", 5, 0)]
    [InlineData("Collatz", 5, (long)int.MaxValue + 1)]
    [InlineData("99", 5, 0)]
    public void Terms_RejectBadArguments(string kind, int count, long start) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NumberSequence.Terms(Enum.Parse<SequenceKind>(kind), count, start));
}
