using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text.Rules;
using Halcyon.Domain;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Lines;

public class PrintableTextTests
{
    [Theory]
    [InlineData("")]
    [InlineData("World")]
    [InlineData("Wörld 世界 ☺")]
    public void Require_AcceptsPrintableText(string text) => Assert.Equal(text, PrintableText.Require(text));

    [Fact]
    public void Require_RefusesNullNamingTheParameter() =>
        Assert.Equal("who", Assert.Throws<ArgumentNullException>(() => PrintableText.Require(null, "who")).ParamName);

    [Fact]
    public void Require_NamesTheCodeAndPositionOfTheFirstOffender()
    {
        var failure = Assert.Throws<ArgumentException>(() => PrintableText.Require("ab\u001bc", "who"));

        Assert.Contains("Found U+001B (escape) at position 3.", failure.Message);
        Assert.Equal("who", failure.ParamName);
    }

    [Fact]
    public void ProblemWith_CountsTheOthers() =>
        Assert.Equal("U+0007 (bell) at position 1 and 2 more", PrintableText.ProblemWith("\a​x‮"));

    [Fact]
    public void ProblemWith_IsNullForPrintableText() => Assert.Null(PrintableText.ProblemWith("fine"));

    [Fact]
    public void ProblemWith_RejectsNull() => Assert.Throws<ArgumentNullException>(() => PrintableText.ProblemWith(null!));

    [Fact]
    public void TheStandardRulesRefuseUnprintableValues()
    {
        Assert.Throws<ArgumentException>(() => new Recipient("Wor\u001bld"));
        Assert.Throws<ArgumentException>(() => new Salutation("Hello‮"));
        Assert.Throws<ArgumentException>(() => TextRuleSet.Standard.Apply("​ x"));
    }

    [Fact]
    public void TheStandardRulesStillAcceptOrdinaryValues()
    {
        Assert.Equal("World", new Recipient(" World ").ToString());
        Assert.Equal("Bonjour", new Salutation("Bonjour").ToString());
    }

    [Fact]
    public void ThePrintableRuleNamesTheValueParameterAndPassesNullThrough()
    {
        Assert.Equal("value", Assert.Throws<ArgumentException>(() => TextRules.Printable.Apply("\u0000")).ParamName);
        Assert.Null(TextRules.Printable.Apply(null));
    }

    [Fact]
    public void ProblemWith_CanLeaveLineBreaksToTheSingleLineCheck()
    {
        Assert.Null(PrintableText.ProblemWith("a\r\nb", ignoreLineBreaks: true));
        Assert.Equal("U+001B (escape) at position 3", PrintableText.ProblemWith("\n\n\u001b", ignoreLineBreaks: true));
        Assert.NotNull(PrintableText.ProblemWith("a\nb"));
    }

    [Theory]
    [InlineData('\0', "U+0000 (null)")]
    [InlineData('\a', "U+0007 (bell)")]
    [InlineData('\b', "U+0008 (backspace)")]
    [InlineData('\t', "U+0009 (tab)")]
    [InlineData('\n', "U+000A (line feed)")]
    [InlineData('\f', "U+000C (form feed)")]
    [InlineData('\r', "U+000D (carriage return)")]
    [InlineData('\u001B', "U+001B (escape)")]
    [InlineData('\u007F', "U+007F (delete)")]
    [InlineData('\u200B', "U+200B (zero width space)")]
    [InlineData('\u200E', "U+200E (left-to-right mark)")]
    [InlineData('\u202E', "U+202E (right-to-left override)")]
    [InlineData('\uFEFF', "U+FEFF (byte order mark)")]
    public void ProblemWith_NamesFamiliarCharacters(char character, string expected) =>
        Assert.Equal($"{expected} at position 2", PrintableText.ProblemWith($"a{character}"));

    [Theory]
    [InlineData('\u0085')]
    [InlineData('\u009B')]
    [InlineData('\u2060')]
    public void ProblemWith_GivesOnlyTheCodeForUnfamiliarCharacters(char character) =>
        Assert.Equal($"U+{(int)character:X4} at position 1", PrintableText.ProblemWith($"{character}"));

    [Fact]
    public void ProblemWith_SaysWhatWasBeingLookedFor()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => PrintableText.ProblemWith(null!));
        Assert.Equal("text", failure.ParamName);
        Assert.Contains("unprintable characters", failure.Message);
    }

    [Fact]
    public void Require_NamesTheHelperAndTheCallersArgument()
    {
        string? missing = null;

        var failure = Assert.Throws<ArgumentNullException>(() => PrintableText.Require(missing));

        Assert.Equal("missing", failure.ParamName);
        Assert.Contains("A PrintableText needs a String, and 'missing' was null.", failure.Message);
    }
}
