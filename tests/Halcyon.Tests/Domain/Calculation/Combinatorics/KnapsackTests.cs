using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class KnapsackTests
{
    private static readonly Knapsack.Item[] Items = [new("a", 1, 1), new("b", 3, 4), new("c", 4, 5), new("d", 5, 7)];

    [Fact]
    public void PackFindsTheBestValue() =>
        Assert.Equal(["b", "c"], Knapsack.Pack(Items, 7).Select(item => item.Name));

    [Fact]
    public void GreedyByRatioWouldBeWorseThanTheOptimum()
    {
        Knapsack.Item[] items = [new("big", 10, 60), new("mid", 20, 100), new("small", 30, 120)];

        Assert.Equal(["mid", "small"], Knapsack.Pack(items, 50).Select(item => item.Name));
    }

    [Fact]
    public void NothingFitsWhenEverythingIsTooHeavy() => Assert.Empty(Knapsack.Pack(Items, 0));

    [Fact]
    public void ZeroValueItemsAreNeverWorthTaking() => Assert.Empty(Knapsack.Pack([new("junk", 1, 0)], 5));

    [Fact]
    public void EverythingIsTakenWhenItAllFits() => Assert.Equal(4, Knapsack.Pack(Items, 100).Count);

    [Fact]
    public void ParseReadsNameWeightValue() => Assert.Equal(new Knapsack.Item("tent", 7, 30), Knapsack.Parse("tent:7:30"));

    [Theory]
    [InlineData("tent")]
    [InlineData("tent:7")]
    [InlineData(":7:3")]
    [InlineData("tent:0:3")]
    [InlineData("tent:x:3")]
    [InlineData("tent:7:-1")]
    [InlineData("a:1:2:3")]
    public void ParseRefusesBadItems(string text) => Assert.Throws<FormatException>(() => Knapsack.Parse(text));

    [Fact]
    public void PackRefusesBadLimits()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Knapsack.Pack(Items, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Knapsack.Pack(Items, Knapsack.MostCapacity + 1));
        Assert.Throws<ArgumentException>(() => Knapsack.Pack(Enumerable.Repeat(Items[0], Knapsack.MostItems + 1).ToList(), 5));
    }
}
