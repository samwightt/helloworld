using Halcyon.Domain.Text.Measuring;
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

    [Fact]
    public void AtMost_BoundsByTheGivenLimitAndSaysByHowMuch()
    {
        var rule = TextRules.AtMost(5);

        Assert.Equal("12345", rule.Apply("12345"));
        Assert.Contains("at most 5 characters", Assert.Throws<ArgumentException>(() => rule.Apply("1234567")).Message);
        Assert.Equal("Bounded", Halcyon.Domain.Patterns.Diagnostics.Explanations.Of(rule));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void AtMost_RefusesALimitThatAdmitsNothing(int limit) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextRules.AtMost(limit));

    [Fact]
    public void BoundedTo_AppliesTheStandardRulesAndTheLimit()
    {
        var set = TextRuleSet.BoundedTo(4);

        Assert.Equal("abc", set.Apply("  abc "));
        Assert.Throws<ArgumentException>(() => set.Apply("abcde"));
        Assert.Throws<ArgumentException>(() => set.Apply("   "));
    }

    [Fact]
    public void Measure_CountsVisibleCharactersNotCodeUnits()
    {
        Assert.Equal(0, TextExtent.Measure(""));
        Assert.Equal(5, TextExtent.Measure("World"));
        Assert.Equal(1, TextExtent.Measure("e\u0301"));
        Assert.Equal(1, TextExtent.Measure("\U0001F600"));
        Assert.Equal(1, TextExtent.Measure("\U0001F468\u200D\U0001F469\u200D\U0001F467"));
        Assert.Throws<ArgumentNullException>(() => TextExtent.Measure(null!));
    }

    [Fact]
    public void AtMost_CountsAnEmojiAsOneCharacter()
    {
        var rule = TextRules.AtMost(3);

        Assert.Equal("\U0001F600\U0001F600\U0001F600", rule.Apply("\U0001F600\U0001F600\U0001F600"));
        Assert.Contains("1 too many", Assert.Throws<ArgumentException>(() => rule.Apply("\U0001F600\U0001F600\U0001F600\U0001F600")).Message);
    }

    [Fact]
    public void Overflow_CountsTheExcessAndQuotesTheStart()
    {
        var text = "Dear Valued Customer Number One";

        Assert.Equal("This is 21 too many. It starts \"Dear Valued Customer Nu…\" and the part over the limit starts \"d Customer Number One\".", TextExtent.Overflow(text, 10));
    }

    [Fact]
    public void Overflow_ExplainsHowVisibleCharactersAreCounted()
    {
        var accented = "e\u0301e\u0301e\u0301";

        var message = TextExtent.Overflow(accented, 1);

        Assert.Contains("This is 2 too many.", message);
        Assert.EndsWith("Each visible character counts once, however many code units it takes.", message);
    }

    [Fact]
    public void Overflow_RefusesNull() => Assert.Throws<ArgumentNullException>(() => TextExtent.Overflow(null!, 1));

    [Fact]
    public void Bounded_QuotesTheStartOfATextThatIsTooLong()
    {
        var failure = Assert.Throws<ArgumentException>(() => TextRules.AtMost(5).Apply("Hello there everyone"));

        Assert.Contains("Text is at most 5 characters long. This is 15 too many. It starts \"Hello there everyone\" and the part over the limit starts \"there everyone\".", failure.Message);
    }

    [Fact]
    public void LineText_QuotesTheStartOfALineThatIsTooLong()
    {
        var failure = Assert.Throws<ArgumentException>(() => Halcyon.Domain.Text.Lines.LineText.Require("Hello there everyone", 5));

        Assert.Contains("This is 15 too many. It starts \"Hello there everyone\" and the part over the limit starts \"there everyone\".", failure.Message);
    }

    [Fact]
    public void Bounded_AcceptsTextWhoseCodeUnitsFitWithoutCountingVisibleCharacters()
    {
        Assert.Equal("abcde", TextRules.AtMost(5).Apply("abcde"));
        Assert.Equal("e\u0301e\u0301e\u0301e\u0301", TextRules.AtMost(4).Apply("e\u0301e\u0301e\u0301e\u0301"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Hello, World!")]
    [InlineData("caf\u00E9 na\u00EFve")]
    [InlineData("e\u0301")]
    [InlineData("a\r\nb")]
    [InlineData("tab\there")]
    [InlineData("\U0001F600 grin")]
    [InlineData("\u0300")]
    [InlineData("\u0100\u02FF")]
    [InlineData("\u0080")]
    public void Measure_AgreesWithCountingVisibleCharacters(string text) =>
        Assert.Equal(new System.Globalization.StringInfo(text).LengthInTextElements, TextExtent.Measure(text));

    [Fact]
    public void Measure_SaysThereIsNoText()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => TextExtent.Measure(null!));

        Assert.Contains("no text to measure", failure.Message);
    }

    [Fact]
    public void Explanations_NameTheMissingSubject()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Halcyon.Domain.Patterns.Diagnostics.Explanations.Of(null!));
        Assert.Equal("subject", failure.ParamName);
        Assert.Contains("needs the subject", failure.Message);
    }

    [Fact]
    public void Trimmed_NamesItselfWhenGivenNoText() =>
        Assert.Contains("A TrimmedRule needs a String, and 'value' was null.", Assert.Throws<ArgumentNullException>(() => TextRules.Trimmed.Apply(null)).Message);
}
