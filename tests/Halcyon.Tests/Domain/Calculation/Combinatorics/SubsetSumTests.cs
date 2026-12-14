using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class SubsetSumTests
{
    private static readonly int[] Classic = [3, 34, 4, 12, 5, 2];

    [Fact]
    public void FindListsSelectionsInInputOrder() =>
        Assert.Equal(["3 4 2", "4 5"], SubsetSum.Find(Classic, 9).Select(found => string.Join(' ', found)));

    [Fact]
    public void CountAgreesWithFind()
    {
        Assert.Equal(2, (int)SubsetSum.Count(Classic, 9));
        Assert.Equal(SubsetSum.Find(Classic, 9).Count(), (int)SubsetSum.Count(Classic, 9));
    }

    [Fact]
    public void EqualNumbersAtDifferentPositionsCountSeparately()
    {
        Assert.Equal(6, (int)SubsetSum.Count([1, 1, 1, 1], 2));
        Assert.Equal(6, SubsetSum.Find([1, 1, 1, 1], 2).Count());
    }

    [Fact]
    public void AnUnreachableTargetHasNoSelections()
    {
        Assert.Equal(0, (int)SubsetSum.Count([1, 2], 10));
        Assert.Empty(SubsetSum.Find([1, 2], 10));
        Assert.Empty(SubsetSum.Find([5], 3));
    }

    [Fact]
    public void ABigInputIsCountedExactly() =>
        Assert.Equal(System.Numerics.BigInteger.Parse("126410606437752"), SubsetSum.Count(Enumerable.Repeat(1, 50).ToList(), 25));

    [Fact]
    public void FindIsLazy() => Assert.Single(SubsetSum.Find(Enumerable.Repeat(1, 60).ToList(), 30).Take(1));

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SubsetSum.Count([1], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SubsetSum.Count([1], SubsetSum.MostTarget + 1));
        Assert.Throws<ArgumentException>(() => SubsetSum.Count([0, 1], 1));
        Assert.Throws<ArgumentException>(() => SubsetSum.Find(Enumerable.Repeat(1, 61).ToList(), 5));
    }
}
