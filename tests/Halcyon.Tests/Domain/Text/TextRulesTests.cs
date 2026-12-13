using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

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
}
