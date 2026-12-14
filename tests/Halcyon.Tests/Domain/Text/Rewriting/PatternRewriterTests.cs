using Halcyon.Domain.Text.Rewriting;

namespace Halcyon.Tests.Domain.Text.Rewriting;

public class PatternRewriterTests
{
    [Fact]
    public void ItReplacesEveryMatch() => Assert.Equal("b b", new PatternRewriter("a", false).Replace("a a", "b"));

    [Fact]
    public void ItInsertsGroups() =>
        Assert.Equal("1815: Ada", new PatternRewriter(@"(?<n>\w+) (?<y>\d+)", false).Replace("Ada 1815", "${y}: ${n}"));

    [Fact]
    public void CaseMattersUnlessIgnored()
    {
        Assert.Equal("xx", new PatternRewriter("a", true).Replace("aA", "x"));
        Assert.Equal("xA", new PatternRewriter("a", false).Replace("aA", "x"));
    }

    [Theory]
    [InlineData("b+", "abbc", true)]
    [InlineData("x", "abbc", false)]
    [InlineData("^b", "a\nb", true)]
    public void IsMatchTellsWhetherThePatternAppearsAnywhere(string pattern, string text, bool expected) =>
        Assert.Equal(expected, new PatternRewriter(pattern, false).IsMatch(text));

    [Fact]
    public void IsMatchHonoursIgnoreCase() => Assert.True(new PatternRewriter("ABC", true).IsMatch("xabcx"));

    [Fact]
    public void AnchorsMatchAtEveryLine() => Assert.Equal("> a\n> b", new PatternRewriter("^", false).Replace("a\nb", "> "));

    [Fact]
    public void MatchesListsEachMatchOrItsRewrite()
    {
        var rewriter = new PatternRewriter(@"(\d+)-(\d+)", false);

        Assert.Equal(["1-2", "3-4"], rewriter.Matches("1-2 and 3-4"));
        Assert.Equal(["2:1", "4:3"], rewriter.Matches("1-2 and 3-4", "$2:$1"));
        Assert.Empty(rewriter.Matches("none"));
    }

    [Fact]
    public void ARunawayPatternIsAbandoned()
    {
        var rewriter = new PatternRewriter("(a+)+$", false);

        Assert.Contains("took too long", Assert.Throws<InvalidOperationException>(() => rewriter.Matches(new string('a', 60) + "!")).Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("(")]
    [InlineData("[")]
    public void BadPatternsAreRefused(string pattern) => Assert.ThrowsAny<ArgumentException>(() => new PatternRewriter(pattern, false));

    [Fact]
    public void NullsAreRefused()
    {
        var rewriter = new PatternRewriter("a", false);

        Assert.Throws<ArgumentNullException>(() => new PatternRewriter(null!, false));
        Assert.Throws<ArgumentNullException>(() => rewriter.Replace(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => rewriter.Replace("a", null!));
        Assert.Throws<ArgumentNullException>(() => rewriter.Matches(null!));
    }
}
