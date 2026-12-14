using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Rules;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Lines;

public class SingleLineTextTests
{
    [Theory]
    [InlineData("")]
    [InlineData("Hello")]
    [InlineData(", ")]
    public void Require_ReturnsTextWithoutLineBreaks(string text) => Assert.Same(text, SingleLineText.Require(text));

    [Fact]
    public void Require_NamesALineFeedAndItsPosition()
    {
        var failure = Assert.Throws<ArgumentException>(() => SingleLineText.Require("ab\ncd", "line"));

        Assert.Equal("line", failure.ParamName);
        Assert.Contains("a line feed at position 3", failure.Message);
    }

    [Fact]
    public void Require_NamesACarriageReturn() =>
        Assert.Contains("a carriage return at position 1", Assert.Throws<ArgumentException>(() => SingleLineText.Require("\rx")).Message);

    [Fact]
    public void Require_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => SingleLineText.Require(null));

    [Fact]
    public void SingleLineRule_PassesNullOnForTheNotBlankRuleToJudgeAndRefusesInteriorBreaks()
    {
        Assert.Null(TextRules.SingleLine.Apply(null));
        Assert.Equal("a b", TextRules.SingleLine.Apply("a b"));
        Assert.Throws<ArgumentException>(() => TextRules.SingleLine.Apply("a\nb"));
    }

    [Fact]
    public void StandardRules_StillTrimATrailingBreakButRefuseAnInteriorOne()
    {
        Assert.Equal("World", TextRuleSet.Standard.Apply("World\n"));
        Assert.Throws<ArgumentException>(() => TextRuleSet.Standard.Apply("Wor\nld"));
    }

    [Fact]
    public void Greeting_PartsCannotCarryALineBreak()
    {
        Assert.Throws<ArgumentException>(() => new Recipient("Wor\nld"));
        Assert.Throws<ArgumentException>(() => new Salutation("Hel\r\nlo"));
    }

    [Fact]
    public void Separator_AndTerminatorRefuseLineBreaks()
    {
        Assert.Throws<ArgumentException>(() => new Separator(",\n"));
        Assert.Throws<ArgumentException>(() => new Terminator("!\r"));
    }

    [Theory]
    [InlineData("ab\ncd", "a line feed at position 3")]
    [InlineData("a\r", "a carriage return at position 2")]
    [InlineData("\r\n", "a carriage return at position 1")]
    public void ProblemWith_NamesTheFirstBreakAndItsPosition(string text, string expected) =>
        Assert.Equal(expected, SingleLineText.ProblemWith(text));

    [Theory]
    [InlineData("")]
    [InlineData("one line")]
    public void ProblemWith_IsNullForASingleLine(string text) =>
        Assert.Null(SingleLineText.ProblemWith(text));

    [Fact]
    public void ProblemWith_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => SingleLineText.ProblemWith(null!));

    [Fact]
    public void ProblemWith_SaysWhatWasBeingLookedFor()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => SingleLineText.ProblemWith(null!));
        Assert.Equal("text", failure.ParamName);
        Assert.Contains("a line break", failure.Message);
    }

    [Fact]
    public void Require_NamesTheHelperAndTheCallersArgument()
    {
        string? missing = null;

        var failure = Assert.Throws<ArgumentNullException>(() => SingleLineText.Require(missing));

        Assert.Equal("missing", failure.ParamName);
        Assert.Contains("A SingleLineText needs a String, and 'missing' was null.", failure.Message);
    }
}
