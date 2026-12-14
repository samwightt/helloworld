using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class IntegerPartitionsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(5, 7)]
    [InlineData(10, 42)]
    [InlineData(100, 190569292)]
    public void CountsMatchTheKnownValues(int n, long expected) => Assert.Equal((BigInteger)expected, IntegerPartitions.Count(n, IntegerPartitions.Most, false));

    [Theory]
    [InlineData(10, 10)]
    [InlineData(20, 64)]
    public void DistinctPartitionsEqualTheOddPartCount(int n, long expected) => Assert.Equal((BigInteger)expected, IntegerPartitions.Count(n, IntegerPartitions.Most, true));

    [Fact]
    public void ALargestPartCapReducesTheCount() => Assert.Equal((BigInteger)14, IntegerPartitions.Count(10, 3, false));

    [Fact]
    public void ThousandIsHuge() => Assert.True(IntegerPartitions.Count(1000, 1000, false) > BigInteger.Pow(10, 30));

    [Fact]
    public void ListingStartsWithTheWholeNumberAndIsInDecreasingOrder() =>
        Assert.Equal(["5", "4 1", "3 2", "3 1 1", "2 2 1", "2 1 1 1", "1 1 1 1 1"], IntegerPartitions.List(5, 5, false).Select(p => string.Join(' ', p)));

    [Theory]
    [InlineData(12, 12, false)]
    [InlineData(12, 4, false)]
    [InlineData(15, 15, true)]
    [InlineData(15, 6, true)]
    public void TheListLengthAgreesWithTheCount(int n, int largest, bool distinct)
    {
        var listed = IntegerPartitions.List(n, largest, distinct).ToList();
        Assert.Equal(IntegerPartitions.Count(n, largest, distinct), listed.Count);
        Assert.All(listed, p => Assert.Equal(n, p.Sum()));
        Assert.All(listed, p => Assert.True(p.Max() <= largest));
    }

    [Fact]
    public void DistinctListsHaveNoRepeats() => Assert.All(IntegerPartitions.List(14, 14, true), p => Assert.Equal(p.Count, p.Distinct().Count()));

    [Fact]
    public void ZeroHasOneEmptyPartition() => Assert.Single(IntegerPartitions.List(0, 1, false), p => p.Count == 0);

    [Fact]
    public void ListingIsLazy() => Assert.Equal(3, IntegerPartitions.List(1000, 1000, false).Take(3).Count());

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1001, 1)]
    [InlineData(5, 0)]
    public void OutOfRangeArgumentsAreRefused(int n, int largest) => Assert.Throws<ArgumentOutOfRangeException>(() => IntegerPartitions.Count(n, largest, false));
}
