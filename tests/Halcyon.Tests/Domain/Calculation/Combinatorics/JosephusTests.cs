using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class JosephusTests
{
    [Fact]
    public void TheClassicSevenByThreeOrder() => Assert.Equal([3, 6, 2, 7, 5, 1, 4], Josephus.Order(7, 3));

    [Fact]
    public void SkippingOneEliminatesInSeatOrder() => Assert.Equal([1, 2, 3, 4], Josephus.Order(4, 1));

    [Fact]
    public void SkippingTwoLeavesThePowerOfTwoRuleSurvivor() => Assert.Equal(19, Josephus.Survivor(41, 2));

    [Fact]
    public void TheClassicFortyOneByThreeSurvivorIsSeat31() => Assert.Equal(31, Josephus.Survivor(41, 3));

    [Theory]
    [InlineData(1, 5)]
    [InlineData(2, 1)]
    [InlineData(10, 3)]
    [InlineData(57, 7)]
    [InlineData(100, 1000)]
    public void TheRecurrenceAgreesWithTheSimulation(int people, int skip) =>
        Assert.Equal(Josephus.Order(people, skip)[^1], Josephus.Survivor(people, skip));

    [Fact]
    public void EveryoneIsEliminatedExactlyOnce() => Assert.Equal(Enumerable.Range(1, 30), Josephus.Order(30, 4).Order());

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10_001, 1)]
    [InlineData(3, 0)]
    [InlineData(3, 1_000_001)]
    public void OutOfRangeArgumentsAreRefused(int people, int skip)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Josephus.Order(people, skip));
        Assert.Throws<ArgumentOutOfRangeException>(() => Josephus.Survivor(people, skip));
    }
}
