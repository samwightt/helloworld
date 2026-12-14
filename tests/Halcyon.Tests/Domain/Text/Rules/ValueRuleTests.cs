using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text.Rules.Standard;

namespace Halcyon.Tests.Domain.Text.Rules;

public class ValueRuleTests
{
    private sealed class Shouting(MissingText whenMissing) : ValueRule("Shouting", whenMissing)
    {
        protected override string Transform(string text) => text.ToUpperInvariant();
    }

    [Fact]
    public void Apply_HandsPresentTextToTransform() =>
        Assert.Equal("HI", new Shouting(MissingText.PassOn).Apply("hi"));

    [Fact]
    public void Apply_PassesMissingTextOnWhenToldTo() =>
        Assert.Null(new Shouting(MissingText.PassOn).Apply(null));

    [Fact]
    public void Apply_RefusesMissingTextWhenToldToAndNamesTheRule()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new Shouting(MissingText.Refuse).Apply(null));
        Assert.Equal("value", failure.ParamName);
        Assert.Contains("Shouting", failure.Message);
    }

    private sealed class Forgetful() : ValueRule("Forgetful", MissingText.PassOn)
    {
        protected override string Transform(string text) => null!;
    }

    [Fact]
    public void Apply_RefusesATransformThatReturnsNothing() =>
        Assert.Contains("Forgetful returned no text", Assert.ThrowsAny<Exception>(() => new Forgetful().Apply("x")).Message);

    [Fact]
    public void Constructor_RefusesAnUndefinedPolicy() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Shouting((MissingText)42));

    private sealed class Defaulting() : ValueRule("Defaulting", MissingText.Judge)
    {
        protected override string Transform(string text) => text;

        protected override string? WhenMissing() => "fallback";
    }

    private sealed class Undecided() : ValueRule("Undecided", MissingText.Judge)
    {
        protected override string Transform(string text) => text;
    }

    [Fact]
    public void Apply_LetsAJudgingRuleAnswerForMissingText() =>
        Assert.Equal("fallback", new Defaulting().Apply(null));

    [Fact]
    public void Apply_RefusesMissingTextWhenAJudgingRuleDoesNotOverride() =>
        Assert.Throws<ArgumentNullException>(() => new Undecided().Apply(null));

    [Fact]
    public void NotBlank_RefusesMissingAndBlankTextAndKeepsTheRest()
    {
        Assert.Throws<ArgumentNullException>(() => TextRules.NotBlank.Apply(null));
        Assert.Throws<ArgumentException>(() => TextRules.NotBlank.Apply("  "));
        Assert.Equal(" a ", TextRules.NotBlank.Apply(" a "));
    }

    [Fact]
    public void StandardRules_KeepTheirNullPolicies()
    {
        Assert.Throws<ArgumentNullException>(() => TextRules.Trimmed.Apply(null));
        Assert.Null(TextRules.SingleLine.Apply(null));
        Assert.Null(TextRules.Printable.Apply(null));
        Assert.Null(TextRules.Composed.Apply(null));
        Assert.Null(TextRules.Bounded.Apply(null));
    }
}
