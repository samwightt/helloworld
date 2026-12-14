using Halcyon.Domain.Text.Rules;

namespace Halcyon.Tests.Domain.Text.Rules;

public class RuleGrowthTests
{
    private sealed class Repeating(int times) : ITextRule
    {
        public string? Apply(string? text) => string.Concat(Enumerable.Repeat(text, times));

        public override string ToString() => "Repeating";
    }

    [Theory]
    [InlineData(0, 8)]
    [InlineData(10, 48)]
    public void Allowed_IsTheFactorPlusSlack(int length, int expected) =>
        Assert.Equal(expected, RuleGrowth.Allowed(length));

    [Fact]
    public void Allowed_RefusesANegativeLength() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RuleGrowth.Allowed(-1));

    [Fact]
    public void Verify_PassesNullsAndModestChangesThrough()
    {
        var place = new RulePlace(0, 1);
        Assert.Null(RuleGrowth.Verify(new Repeating(1), place, null, null));
        Assert.Equal("ab", RuleGrowth.Verify(new Repeating(1), place, "a", "ab"));
    }

    [Fact]
    public void Apply_RefusesARuleThatInflatesTheText()
    {
        var set = TextRuleSet.Of([new Repeating(10)]);
        var failure = Assert.ThrowsAny<Exception>(() => set.Apply("hello world"));
        Assert.Contains("inflated the text", failure.Message);
        Assert.Contains("11 characters became 110", failure.Message);
    }

    [Fact]
    public void Apply_LetsTheStandardRulesRunUntouched() =>
        Assert.Equal("héllo", TextRuleSet.Standard.Apply("  héllo "));
}
