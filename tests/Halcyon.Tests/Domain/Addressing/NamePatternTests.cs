using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NamePatternTests
{
    [Theory]
    [InlineData("Ada", "ada", true)]
    [InlineData("Ada", "Adam", false)]
    [InlineData("A*", "Ada", true)]
    [InlineData("A*", "a", true)]
    [InlineData("A*", "Bea", false)]
    [InlineData("*son", "Nilsson", true)]
    [InlineData("*son", "Sonia", false)]
    [InlineData("*a*", "Grace", true)]
    [InlineData("*a*", "Linus", false)]
    [InlineData("A?a", "Ada", true)]
    [InlineData("A?a", "Aa", false)]
    [InlineData("*", "Anyone", true)]
    [InlineData("G*e", "Grace", true)]
    [InlineData("G*e", "Grac", false)]
    [InlineData("a*b*c", "aXXbYYc", true)]
    [InlineData("a*b*c", "aXXcYYb", false)]
    [InlineData(" Ada ", " ADA", true)]
    public void IsMatch_MatchesTheWholeNameIgnoringCase(string pattern, string name, bool expected) =>
        Assert.Equal(expected, new NamePattern(pattern).IsMatch(name));

    [Fact]
    public void IsWildcard_SaysWhetherThePatternCanMatchSeveralPeople()
    {
        Assert.True(new NamePattern("A*").IsWildcard);
        Assert.True(new NamePattern("A?").IsWildcard);
        Assert.False(new NamePattern("Ada").IsWildcard);
    }

    [Fact]
    public void ToString_GivesTheTrimmedPattern() =>
        Assert.Equal("A*", new NamePattern(" A* ").ToString());

    [Fact]
    public void Members_RefuseNullAndBlank()
    {
        Assert.Throws<ArgumentNullException>(() => new NamePattern(null!));
        Assert.Throws<ArgumentException>(() => new NamePattern("  "));
        Assert.Throws<ArgumentNullException>(() => new NamePattern("a").IsMatch(null!));
    }
}
