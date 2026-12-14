using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class ArrangementsTests
{
    private static readonly string[] Letters = ["a", "b", "c"];

    private static string[] Words(IEnumerable<IReadOnlyList<string>> lists) => [.. lists.Select(list => string.Concat(list))];

    [Fact]
    public void PermutationsAreInPositionOrder() =>
        Assert.Equal(["abc", "acb", "bac", "bca", "cab", "cba"], Words(Arrangements.Permutations(Letters, 3)));

    [Fact]
    public void PartialPermutationsChooseOrderedPairs() =>
        Assert.Equal(["ab", "ac", "ba", "bc", "ca", "cb"], Words(Arrangements.Permutations(Letters, 2)));

    [Fact]
    public void CombinationsKeepInputOrder() =>
        Assert.Equal(["ab", "ac", "bc"], Words(Arrangements.Combinations(Letters, 2)));

    [Fact]
    public void ChoosingNothingGivesOneEmptyArrangement()
    {
        Assert.Single(Arrangements.Permutations(Letters, 0));
        Assert.Single(Arrangements.Combinations(Letters, 0));
    }

    [Fact]
    public void ListingMatchesTheCounts()
    {
        Assert.Equal(60, Arrangements.Permutations(new[] { 1, 2, 3, 4, 5 }, 3).Count());
        Assert.Equal(60, (int)Arrangements.CountPermutations(5, 3));
        Assert.Equal(10, Arrangements.Combinations(new[] { 1, 2, 3, 4, 5 }, 3).Count());
        Assert.Equal(10, (int)Arrangements.CountCombinations(5, 3));
    }

    [Fact]
    public void CountsAreBigIntegers()
    {
        Assert.Equal(System.Numerics.BigInteger.Parse("15511210043330985984000000"), Arrangements.CountPermutations(25, 25));
        Assert.Equal(1, (int)Arrangements.CountCombinations(10, 10));
    }

    [Fact]
    public void HugeListsAreLazy() => Assert.Equal(3, Arrangements.Permutations(Enumerable.Range(1, 30).ToList(), 30).Take(3).Count());

    [Fact]
    public void BadSizesAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrangements.Permutations(Letters, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrangements.Combinations(Letters, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrangements.CountPermutations(2, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrangements.CountCombinations(2, -1));
    }
}
