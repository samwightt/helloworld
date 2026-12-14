using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class CoinChangeTests
{
    private static readonly IReadOnlyList<int> Us = [25, 10, 5, 1];

    [Fact]
    public void NormaliseSortsDescendingAndMergesDuplicates() => Assert.Equal([5, 3, 1], CoinChange.Normalise([1, 3, 5, 3]));

    [Theory]
    [InlineData()]
    [InlineData(0)]
    [InlineData(-3, 1)]
    public void NormaliseRefusesBadSets(params int[] values) => Assert.Throws<ArgumentException>(() => CoinChange.Normalise(values));

    [Fact]
    public void NormaliseRefusesTooManyValues() => Assert.Throws<ArgumentException>(() => CoinChange.Normalise(Enumerable.Range(1, 21)));

    [Fact]
    public void FewestMakesChange() => Assert.Equal([25, 25, 10, 1, 1, 1], CoinChange.Fewest(63, Us));

    [Fact]
    public void FewestBeatsGreedyWhereGreedyFails()
    {
        IReadOnlyList<int> odd = [4, 3, 1];

        Assert.Equal([3, 3], CoinChange.Fewest(6, odd));
        Assert.Equal([4, 1, 1], CoinChange.Greedy(6, odd));
    }

    [Fact]
    public void ZeroNeedsNoCoins() => Assert.Empty(CoinChange.Fewest(0, Us)!);

    [Fact]
    public void AnImpossibleAmountIsNull()
    {
        Assert.Null(CoinChange.Fewest(3, [5, 2]));
        Assert.Null(CoinChange.Greedy(3, [5, 2]));
    }

    [Fact]
    public void GreedyCanGetStuckWhereAnAnswerExists()
    {
        IReadOnlyList<int> coins = [4, 3];

        Assert.Null(CoinChange.Greedy(6, coins));
        Assert.Equal([3, 3], CoinChange.Fewest(6, coins));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(7, 2)]
    [InlineData(100, 242)]
    public void WaysCountsCombinations(int amount, int expected) => Assert.Equal(expected, (int)CoinChange.Ways(amount, Us));

    [Fact]
    public void AmountsOutOfRangeAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CoinChange.Fewest(-1, Us));
        Assert.Throws<ArgumentOutOfRangeException>(() => CoinChange.Greedy(CoinChange.MostAmount + 1, Us));
        Assert.Throws<ArgumentOutOfRangeException>(() => CoinChange.Ways(-1, Us));
    }
}
