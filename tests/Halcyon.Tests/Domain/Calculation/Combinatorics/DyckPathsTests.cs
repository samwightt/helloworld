using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class DyckPathsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(3, 5)]
    [InlineData(4, 14)]
    [InlineData(10, 16796)]
    public void CountsAreCatalanNumbers(int pairs, long expected) => Assert.Equal((BigInteger)expected, DyckPaths.Count(pairs));

    [Fact]
    public void TheHundredthCatalanNumberIsExact() =>
        Assert.Equal(BigInteger.Parse("896519947090131496687170070074100632420837521538745909320"), DyckPaths.Count(100));

    [Fact]
    public void ListingIsInDictionaryOrderWithOpeningFirst() =>
        Assert.Equal(["((()))", "(()())", "(())()", "()(())", "()()()"], DyckPaths.List(3));

    [Fact]
    public void ZeroPairsIsTheEmptyString() => Assert.Equal([string.Empty], DyckPaths.List(0));

    [Theory]
    [InlineData(5)]
    [InlineData(7)]
    public void ListingAgreesWithTheCountAndIsBalanced(int pairs)
    {
        var words = DyckPaths.List(pairs).ToList();
        Assert.Equal(DyckPaths.Count(pairs), words.Count);
        Assert.Equal(words.Count, words.Distinct().Count());
        Assert.All(words, word => Assert.Equal(DyckPaths.Draw(word).Count > 0, word.Length > 0));
    }

    [Fact]
    public void AtMatchesTheListedPosition()
    {
        var words = DyckPaths.List(6).ToList();
        for (var index = 0; index < words.Count; index++)
        {
            Assert.Equal(words[index], DyckPaths.At(6, index));
        }
    }

    [Fact]
    public void AtWorksForHugeIndexesWithoutListing() => Assert.Equal("()()()()()()()()()()", DyckPaths.At(10, 16795));

    [Fact]
    public void ListingIsLazy() => Assert.Equal(2, DyckPaths.List(200).Take(2).Count());

    [Fact]
    public void DrawingMakesMountains() => Assert.Equal(["  /\\", " /  \\", "/    \\"], DyckPaths.Draw("((()))"));

    [Fact]
    public void ValleysAreDrawnBetweenPeaks() => Assert.Equal(["/\\/\\"], DyckPaths.Draw("()()"));

    [Theory]
    [InlineData(")(")]
    [InlineData("(()")]
    [InlineData("(x)")]
    public void UnbalancedStringsCannotBeDrawn(string word) => Assert.Throws<ArgumentException>(() => DyckPaths.Draw(word));

    [Theory]
    [InlineData(-1)]
    [InlineData(201)]
    public void OutOfRangePairsAreRefused(int pairs) => Assert.Throws<ArgumentOutOfRangeException>(() => DyckPaths.Count(pairs));

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void OutOfRangeIndexesAreRefused(int index) => Assert.Throws<ArgumentOutOfRangeException>(() => DyckPaths.At(3, index));
}
