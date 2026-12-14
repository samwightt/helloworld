using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text.Rules.Standard;

namespace Halcyon.Tests.Domain.Text.Rules;

public class StandardRuleTests
{
    [Fact]
    public void Composed_HandsAlreadyNormalizedTextBackAsTheSameInstance()
    {
        var text = new string(['h', 'i']) + "é";
        Assert.Same(text, TextRules.Composed.Apply(text));
    }

    [Fact]
    public void Composed_ComposesACombiningAccent() =>
        Assert.Equal("é", TextRules.Composed.Apply("é"));

    [Fact]
    public void Composed_PassesNullOnAndRefusesALoneSurrogate()
    {
        Assert.Null(TextRules.Composed.Apply(null));
        var failure = Assert.Throws<ArgumentException>(() => TextRules.Composed.Apply("a\uD800"));
        Assert.StartsWith("Text must be valid Unicode.", failure.Message);
    }

    [Theory]
    [InlineData("abc", true)]
    [InlineData("é", true)]
    [InlineData("é", false)]
    public void Normalizes_SaysWhetherFormCWouldChangeTheText(string text, bool expected) =>
        Assert.Equal(expected, ComposedRule.Normalizes(text));

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void BoundedRule_RefusesANonPositiveLimitItself(int limit) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedRule(limit));

    [Fact]
    public void BoundedRule_AllowsTextAtTheLimitAndRefusesBeyondIt()
    {
        var rule = new BoundedRule(3);
        Assert.Equal("abc", rule.Apply("abc"));
        Assert.Contains("at most 3 characters", Assert.Throws<ArgumentException>(() => rule.Apply("abcd")).Message);
    }
}

public class ComposedRuleLocateTests
{
    [Fact]
    public void Locate_SaysNothingForPlainAndWellPairedText()
    {
        Assert.Equal("", ComposedRule.Locate("abc"));
        Assert.Equal("", ComposedRule.Locate("a\uD83D\uDE00b"));
    }

    [Fact]
    public void Locate_PointsAtTheFirstUnpairedSurrogate()
    {
        const string Prefix = " The first unpaired surrogate is at position ";
        Assert.Equal(Prefix + "1.", ComposedRule.Locate("a\uD800"));
        Assert.Equal(Prefix + "0.", ComposedRule.Locate("\uDC00x"));
        Assert.Equal(Prefix + "2.", ComposedRule.Locate("\uD83D\uDE00\uD83D"));
    }

    [Fact]
    public void Apply_SaysWhereTheBadCharacterIs() =>
        Assert.Contains("position 1", Assert.Throws<ArgumentException>(() => TextRules.Composed.Apply("a\uD800")).Message);
}
