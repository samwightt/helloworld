using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Rules;

public class TextRuleSetTests
{
    private sealed class DroppingRule : ITextRule
    {
        public string? Apply(string? text) => null;
    }

    private sealed class UpperRule : ITextRule
    {
        public string? Apply(string? text) => text?.ToUpperInvariant();
    }

    [Theory]
    [InlineData("  World ", "World")]
    [InlineData("Hi", "Hi")]
    public void Standard_TrimsPresentText(string raw, string expected) =>
        Assert.Equal(expected, TextRuleSet.Standard.Apply(raw));

    [Fact]
    public void Standard_RefusesBlankText() =>
        Assert.Throws<ArgumentException>(() => TextRuleSet.Standard.Apply("  "));

    [Fact]
    public void Standard_NamesTheValueParameterForMissingText() =>
        Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => TextRuleSet.Standard.Apply(null)).ParamName);

    [Fact]
    public void Apply_WithNoRules_ReturnsTheTextUnchanged() =>
        Assert.Equal("  as is ", TextRuleSet.Of([]).Apply("  as is "));

    [Fact]
    public void Apply_WithNoRules_RefusesMissingText() =>
        Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => TextRuleSet.Of([]).Apply(null)).ParamName);

    [Fact]
    public void Then_AppendsARuleWithoutChangingTheOriginal()
    {
        var extended = TextRuleSet.Standard.Then(new UpperRule());

        Assert.Equal("WORLD", extended.Apply(" World "));
        Assert.Equal("World", TextRuleSet.Standard.Apply(" World "));
    }

    [Fact]
    public void Apply_NamesARuleThatDropsPresentText()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => TextRuleSet.Of([new DroppingRule()]).Apply("text"));

        Assert.Contains(nameof(DroppingRule), failure.Message);
        Assert.Contains("(the only rule)", failure.Message);
    }

    [Fact]
    public void Apply_LetsARuleReturnNothingForMissingText() =>
        Assert.Throws<ArgumentNullException>(() => TextRuleSet.Of([new DroppingRule()]).Apply(null));

    [Fact]
    public void Of_RejectsNullRulesAndNullElements()
    {
        Assert.Throws<ArgumentNullException>(() => TextRuleSet.Of(null!));
        Assert.Throws<ArgumentNullException>(() => TextRuleSet.Of([null!]));
        Assert.Throws<ArgumentNullException>(() => TextRuleSet.Standard.Then(null!));
    }

    [Fact]
    public void Apply_SaysWhereInTheSetTheDroppingRuleStands()
    {
        var set = TextRuleSet.Of([TextRules.Trimmed, new DroppingRule(), TextRules.NotBlank]);

        var failure = Assert.Throws<InvalidOperationException>(() => set.Apply(" text "));

        Assert.Contains("(rule 2 of 3)", failure.Message);
    }

    [Fact]
    public void Short_IsTheStandardRulesPlusALengthLimit() =>
        Assert.Equal("NotBlank > Trimmed > Composed > SingleLine > Printable > Bounded", TextRuleSet.Short.Describe());

    [Fact]
    public void Standard_AcceptsLongTextThatShortRefuses()
    {
        var long_ = new string('a', TextRules.LongestText + 1);

        Assert.Equal(long_, TextRuleSet.Standard.Apply(long_));
        Assert.Throws<ArgumentException>(() => TextRuleSet.Short.Apply(long_));
    }

    [Fact]
    public void Describe_NamesTheStandardRulesInOrder() =>
        Assert.Equal("NotBlank > Trimmed > Composed > SingleLine > Printable", TextRuleSet.Standard.Describe());

    [Fact]
    public void Of_RefusesTheSameKindOfRuleTwice()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => TextRuleSet.Of([TextRules.Trimmed, TextRules.NotBlank, new UpperRule(), new UpperRule()]));

        Assert.Contains("Repeated: UpperRule", failure.Message);
    }

    [Fact]
    public void Then_RefusesARuleOfAKindAlreadyInTheSet() =>
        Assert.Throws<InvalidOperationException>(() => TextRuleSet.Of([new UpperRule()]).Then(new UpperRule()));

    [Fact]
    public void Apply_ListsEveryRuleWhenOneDropsTheText()
    {
        var set = TextRuleSet.Of([TextRules.Trimmed, new DroppingRule()]);

        var failure = Assert.Throws<InvalidOperationException>(() => set.Apply("x"));

        Assert.EndsWith("Rules: Trimmed > DroppingRule.", failure.Message);
    }

    [Fact]
    public void TheStandardRulesNameThemselvesInFailures()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => TextRuleSet.Of([TextRules.Trimmed, new DroppingRule()]).Apply(" x "));

        Assert.Contains("DroppingRule (rule 2 of 2)", failure.Message);
    }

    private sealed class Called(string name) : Halcyon.Domain.Patterns.Diagnostics.Named(name), ITextRule
    {
        public string? Apply(string? text) => text;
    }

    private sealed class AlsoCalled(string name) : Halcyon.Domain.Patterns.Diagnostics.Named(name), ITextRule
    {
        public string? Apply(string? text) => text;
    }

    [Fact]
    public void Of_RefusesTwoKindsOfRuleThatShareAName()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => TextRuleSet.Of([new Called("Same"), new AlsoCalled("Same")]));

        Assert.Contains("name of its own", failure.Message);
        Assert.Contains("Same name: Same", failure.Message);
    }

    [Fact]
    public void Of_AcceptsTwoKindsOfRuleThatSayDifferentThings() =>
        Assert.Equal("One > Two", TextRuleSet.Of([new Called("One"), new AlsoCalled("Two")]).Describe());

    [Fact]
    public void Of_RefusesMoreRulesThanTheLimitAndCountsThem()
    {
        var rules = Enumerable.Range(0, TextRuleSet.MostRules + 1).Select(i => (ITextRule)new Called($"Rule{i}")).ToArray();

        var failure = Assert.Throws<InvalidOperationException>(() => TextRuleSet.Of(rules));

        Assert.Contains($"at most {TextRuleSet.MostRules} rules", failure.Message);
        Assert.Contains($"This one has {TextRuleSet.MostRules + 1}.", failure.Message);
    }

    [Fact]
    public void Of_AcceptsExactlyTheLimit() =>
        Assert.NotNull(TextRuleSet.Of(
            [TextRules.NotBlank, TextRules.Trimmed, TextRules.Composed, TextRules.SingleLine, TextRules.Printable, TextRules.Bounded, new UpperRule(), new Called("One")]));

    [Fact]
    public void Apply_ARefusalNamesTheRuleAndWhereItStandsAndKeepsTheCause()
    {
        var failure = Assert.Throws<ArgumentException>(() => TextRuleSet.Standard.Apply("  "));

        Assert.Contains("(rule 1 of 5) refused the text:", failure.Message);
        Assert.IsAssignableFrom<ArgumentException>(failure.InnerException);
        Assert.DoesNotContain("(Parameter", failure.Message.Replace($"(Parameter '{failure.ParamName}')", string.Empty));
    }

    [Fact]
    public void Apply_ARefusalByALaterRuleSaysWhichOne()
    {
        var failure = Assert.Throws<ArgumentException>(() => TextRuleSet.Standard.Apply("a\u001bb"));

        Assert.Contains("(rule 5 of 5) refused the text:", failure.Message);
        Assert.Contains("U+001B (escape) at position 2", failure.Message);
    }

    [Fact]
    public void Apply_NamesTheRuleSetWhenNoRuleProducedText() =>
        Assert.Contains("A TextRuleSet needs a String, and 'value' was null.", Assert.Throws<ArgumentNullException>(() => TextRuleSet.Of([]).Apply(null)).Message);
}
