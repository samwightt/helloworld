using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class BreachWhileBusyTests
{
    [Fact]
    public void WhileBusy_WordsTheThreePartsAsOneSentence() =>
        Assert.Equal(
            "The line sink was asked to write while it was already writing a line.",
            Breach.WhileBusy("line sink", "to write", "writing a line").Message);

    [Fact]
    public void WhileBusy_TrimsSpacesAndATrailingFullStop() =>
        Assert.Equal(
            "The gate was asked to open while it was already opening.",
            Breach.WhileBusy(" gate ", " to open", " opening. ").Message);

    [Theory]
    [InlineData("", "to x", "y", "subject")]
    [InlineData("x", " ", "y", "asked")]
    [InlineData("x", "to x", "\t", "activity")]
    public void WhileBusy_RefusesABlankPart(string subject, string asked, string activity, string which)
    {
        var failure = Assert.Throws<ArgumentException>(() => Breach.WhileBusy(subject, asked, activity));

        Assert.Equal(which, failure.ParamName);
        Assert.Contains("cannot be blank", failure.Message);
    }

    [Fact]
    public void WhileBusy_RefusesAMissingPart() =>
        Assert.Throws<ArgumentNullException>(() => Breach.WhileBusy(null!, "to x", "y"));

    [Fact]
    public void WhileBusy_ProducesABreachThatRaisesAnInvalidOperation() =>
        Assert.IsType<InvalidOperationException>(Breach.WhileBusy("gate", "to open", "opening").ToException());

    [Theory]
    [InlineData("the gate")]
    [InlineData("A gate")]
    [InlineData("an opener")]
    public void WhileBusy_RefusesASubjectThatBringsItsOwnArticle(string subject)
    {
        var failure = Assert.Throws<ArgumentException>(() => Breach.WhileBusy(subject, "to open", "opening"));

        Assert.Equal("subject", failure.ParamName);
        Assert.Contains("without an article", failure.Message);
    }

    [Theory]
    [InlineData("opening")]
    [InlineData("towards x")]
    public void WhileBusy_RefusesARequestThatDoesNotStartWithToOrFor(string asked)
    {
        var failure = Assert.Throws<ArgumentException>(() => Breach.WhileBusy("gate", asked, "opening"));

        Assert.Equal("asked", failure.ParamName);
        Assert.Contains("must begin with \"to\" or \"for\"", failure.Message);
    }

    [Theory]
    [InlineData("anchor", "an")]
    [InlineData("theatre", "the")]
    public void WhileBusy_AllowsASubjectThatMerelyBeginsWithTheLetters(string subject, string _) =>
        Assert.StartsWith($"The {subject} was asked", Breach.WhileBusy(subject, "to run", "running").Message);
}
