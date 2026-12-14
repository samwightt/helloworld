using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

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
}
