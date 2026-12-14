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

        Assert.Contains("Found U+001B at position 3.", failure.Message);
        Assert.Equal("who", failure.ParamName);
    }

    [Fact]
    public void ProblemWith_CountsTheOthers() =>
        Assert.Equal("U+0007 at position 1 and 2 more", PrintableText.ProblemWith("\a​x‮"));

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
        Assert.Equal("U+001B at position 3", PrintableText.ProblemWith("\n\n\u001b", ignoreLineBreaks: true));
        Assert.NotNull(PrintableText.ProblemWith("a\nb"));
    }
}
