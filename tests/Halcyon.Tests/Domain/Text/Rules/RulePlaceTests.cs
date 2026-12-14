using Halcyon.Domain.Text.Rules;

namespace Halcyon.Tests.Domain.Text.Rules;

public class RulePlaceTests
{
    [Fact]
    public void ToString_SaysTheOnlyRuleForASetOfOne() =>
        Assert.Equal("the only rule", new RulePlace(0, 1).ToString());

    [Theory]
    [InlineData(0, 3, "rule 1 of 3")]
    [InlineData(2, 3, "rule 3 of 3")]
    public void ToString_CountsFromOne(int position, int count, string expected) =>
        Assert.Equal(expected, new RulePlace(position, count).ToString());

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 3)]
    [InlineData(-1, 2)]
    public void Constructor_RefusesAPositionOutsideTheSet(int position, int count) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new RulePlace(position, count));

    [Fact]
    public void Refused_NamesTheRuleAndPlaceAndKeepsTheCause()
    {
        var cause = new ArgumentException("too long", "value");
        var refusal = RuleRefusal.Refused(TextRules.Trimmed, new RulePlace(1, 4), cause);
        Assert.Contains("Trimmed (rule 2 of 4) refused the text: ", refusal.Message);
        Assert.Equal("value", refusal.ParamName);
        Assert.Same(cause, refusal.InnerException);
    }

    [Fact]
    public void Refused_RequiresTheFailure() =>
        Assert.Throws<ArgumentNullException>(() => RuleRefusal.Refused(TextRules.Trimmed, new RulePlace(0, 1), null!));

    [Fact]
    public void Dropped_NamesTheRulePlaceAndSet()
    {
        var failure = RuleRefusal.Dropped(TextRules.Trimmed, new RulePlace(0, 2), "A, B");
        Assert.Contains("Trimmed (rule 1 of 2) dropped the text it was given. Rules: A, B.", failure.Message);
    }
}

public class RuleRefusalGuardTests
{
    [Fact]
    public void Dropped_RefusesABlankSetDescription() =>
        Assert.Throws<ArgumentException>(() => RuleRefusal.Dropped(TextRules.Trimmed, new RulePlace(0, 1), " "));

    [Fact]
    public void Refused_AndDropped_RefuseAMissingRule()
    {
        Assert.Throws<ArgumentNullException>(() => RuleRefusal.Refused(null!, new RulePlace(0, 1), new ArgumentException("x")));
        Assert.Throws<ArgumentNullException>(() => RuleRefusal.Dropped(null!, new RulePlace(0, 1), "A"));
    }
}
