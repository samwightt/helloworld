using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Tests.Domain.Text.Similarity;

public class LongestCommonSubsequenceTests
{
    [Theory]
    [InlineData("AGGTAB", "GXTXAYB", "GTAB")]
    [InlineData("abcdef", "abcdef", "abcdef")]
    [InlineData("abc", "xyz", "")]
    [InlineData("", "abc", "")]
    [InlineData("ABCBDAB", "BDCABA", "BDAB")]
    public void FindsTheLongestSubsequence(string first, string second, string expected) =>
        Assert.Equal(expected.Length, LongestCommonSubsequence.Find(first, second).Text.Length);

    [Fact]
    public void ReportsTheSubsequenceTextAndPositions()
    {
        var found = LongestCommonSubsequence.Find("AGGTAB", "GXTXAYB");

        Assert.Equal("GTAB", found.Text);
        Assert.Equal([1, 3, 4, 5], found.FirstIndexes);
        Assert.Equal([0, 2, 4, 6], found.SecondIndexes);
    }

    [Fact]
    public void PositionsSpellTheSameTextInBothInputs()
    {
        var found = LongestCommonSubsequence.Find("the quick brown fox", "a quiet brown cow");

        Assert.Equal(found.Text, string.Concat(found.FirstIndexes.Select(index => "the quick brown fox"[index])));
        Assert.Equal(found.Text, string.Concat(found.SecondIndexes.Select(index => "a quiet brown cow"[index])));
    }

    [Fact]
    public void IgnoreCaseMatchesAcrossCases()
    {
        Assert.Equal(string.Empty, LongestCommonSubsequence.Find("ABC", "abc").Text);
        Assert.Equal("ABC", LongestCommonSubsequence.Find("ABC", "abc", true).Text);
    }

    [Fact]
    public void TooLongATextIsRefused() =>
        Assert.Throws<ArgumentException>(() => LongestCommonSubsequence.Find(new string('a', LongestCommonSubsequence.MostLength + 1), "a"));
}
