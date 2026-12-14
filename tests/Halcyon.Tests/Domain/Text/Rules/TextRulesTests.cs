using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Rules;

public class TextRulesTests
{
    [Theory]
    [InlineData("World")]
    [InlineData("  padded  ")]
    public void NotBlank_LetsTextWithContentThroughUnchanged(string text) =>
        Assert.Equal(text, TextRules.NotBlank.Apply(text));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void NotBlank_RefusesBlankText(string text) =>
        Assert.Throws<ArgumentException>(() => TextRules.NotBlank.Apply(text));

    [Fact]
    public void NotBlank_RefusesNullWithANullArgumentException()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => TextRules.NotBlank.Apply(null));

        Assert.Equal("value", failure.ParamName);
    }

    [Theory]
    [InlineData("  padded \t", "padded")]
    [InlineData("tight", "tight")]
    [InlineData("two words", "two words")]
    public void Trimmed_RemovesSurroundingWhitespace(string text, string expected) =>
        Assert.Equal(expected, TextRules.Trimmed.Apply(text));

    [Fact]
    public void Trimmed_RequiresPresentText()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => TextRules.Trimmed.Apply(null));

        Assert.Equal("value", failure.ParamName);
    }

    [Fact]
    public void Rules_InOrder_RefuseBlankTextBeforeTrimmingIt() =>
        Assert.Throws<ArgumentException>(() => TextRules.Trimmed.Apply(TextRules.NotBlank.Apply("   ")));

    [Fact]
    public void Normalize_NamesTheValueParameterWhenRefusing()
    {
        var blank = Assert.Throws<ArgumentException>(() => NonBlankText.Normalize("  "));
        var missing = Assert.Throws<ArgumentNullException>(() => NonBlankText.Normalize(null!));

        Assert.Equal("value", blank.ParamName);
        Assert.Equal("value", missing.ParamName);
    }

    [Fact]
    public void Composed_JoinsACombiningAccentToItsLetter()
    {
        var decomposed = "Jose\u0301";

        Assert.Equal("Jos\u00e9", TextRules.Composed.Apply(decomposed));
        Assert.Equal(new Halcyon.Domain.Recipient("Jos\u00e9"), new Halcyon.Domain.Recipient(decomposed));
    }

    [Fact]
    public void Composed_LeavesComposedAndPlainTextAndNullAlone()
    {
        Assert.Equal("World", TextRules.Composed.Apply("World"));
        Assert.Equal("Jos\u00e9", TextRules.Composed.Apply("Jos\u00e9"));
        Assert.Null(TextRules.Composed.Apply(null));
    }

    [Fact]
    public void Composed_RefusesInvalidUnicodeNamingTheValue()
    {
        var failure = Assert.Throws<ArgumentException>(() => TextRules.Composed.Apply("bad\ud800"));

        Assert.Equal("value", failure.ParamName);
        Assert.StartsWith("Text must be valid Unicode.", failure.Message);
    }

    [Fact]
    public void Bounded_AcceptsTextOfExactlyTheLimit() =>
        Assert.Equal(TextRules.LongestText, TextRules.Bounded.Apply(new string('a', TextRules.LongestText))!.Length);

    [Fact]
    public void Bounded_RefusesLongerTextAndSaysByHowMuch()
    {
        var failure = Assert.Throws<ArgumentException>(() => TextRules.Bounded.Apply(new string('a', TextRules.LongestText + 7)));

        Assert.Contains("7 too many", failure.Message);
        Assert.Equal("value", failure.ParamName);
    }

    [Fact]
    public void Bounded_PassesNullThrough() => Assert.Null(TextRules.Bounded.Apply(null));

    [Fact]
    public void TheStandardRulesRefuseAnOverlongName() =>
        Assert.Throws<ArgumentException>(() => new Halcyon.Domain.Recipient(new string('x', TextRules.LongestText + 1)));
}
