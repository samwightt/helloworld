using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Tests.Domain.Text.Similarity;

public class FuzzyTests
{
    [Theory]
    [InlineData("", "", 0)]
    [InlineData("abc", "", 3)]
    [InlineData("", "abc", 3)]
    [InlineData("kitten", "sitting", 3)]
    [InlineData("flaw", "lawn", 2)]
    [InlineData("same", "same", 0)]
    [InlineData("ab", "ba", 2)]
    public void Between_CountsSingleCharacterEdits(string first, string second, int expected)
    {
        Assert.Equal(expected, EditDistance.Between(first, second));
        Assert.Equal(expected, EditDistance.Between(second, first));
    }

    [Fact]
    public void Between_RejectsMissingStrings()
    {
        Assert.Throws<ArgumentNullException>(() => EditDistance.Between(null!, "a"));
        Assert.Throws<ArgumentNullException>(() => EditDistance.Between("a", null!));
    }

    [Fact]
    public void Rank_PutsExactFirstThenEarlierBeforeLater()
    {
        var ranked = FuzzyMatcher.Rank(["cut", "dog", "cat", "cot"], "cat", 1, false);

        Assert.Equal([("cat", 0), ("cut", 1), ("cot", 1)], ranked);
    }

    [Fact]
    public void Rank_DropsFarAndBlankLines() =>
        Assert.Equal([("a", 0)], FuzzyMatcher.Rank(["", "  ", "a", "zzzz"], "a", 1, false));

    [Fact]
    public void Rank_CanIgnoreCase()
    {
        Assert.Empty(FuzzyMatcher.Rank(["CAT"], "cat", 0, false));
        Assert.Equal([("CAT", 0)], FuzzyMatcher.Rank(["CAT"], "cat", 0, true));
    }

    [Fact]
    public void Rank_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => FuzzyMatcher.Rank(null!, "a", 1, false));
        Assert.Throws<ArgumentNullException>(() => FuzzyMatcher.Rank([], null!, 1, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => FuzzyMatcher.Rank([], "a", -1, false));
    }
}
