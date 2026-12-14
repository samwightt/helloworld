using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Tests.Domain.Patterns.Guarding;

public class AbsenceCannotTests
{
    [Fact]
    public void Cannot_WordsTheSentenceAndNamesTheParameter()
    {
        var failure = Absence.Cannot("A gate", "admit", "value", "value");
        Assert.Equal("A gate cannot admit a missing value.", failure.Message.Split(" (Parameter")[0]);
        Assert.Equal("value", failure.ParamName);
    }

    [Fact]
    public void Cannot_TrimsAndDropsATrailingPeriodFromWhatWasMissing() =>
        Assert.StartsWith("A gate cannot admit a missing value.", Absence.Cannot(" A gate ", " admit ", " value. ", "value").Message);

    [Theory]
    [InlineData("", "admit", "value", "value")]
    [InlineData("A gate", " ", "value", "value")]
    [InlineData("A gate", "admit", "", "value")]
    [InlineData("A gate", "admit", "value", "  ")]
    public void Cannot_RefusesBlankParts(string subject, string verb, string what, string parameter) =>
        Assert.Throws<ArgumentException>(() => Absence.Cannot(subject, verb, what, parameter));

    [Fact]
    public void Cannot_RefusesAVerbThatAlreadySaysCannot() =>
        Assert.Equal("verb", Assert.Throws<ArgumentException>(() => Absence.Cannot("A gate", "cannot admit", "value", "value")).ParamName);

    [Fact]
    public void Cannot_RefusesAWhatThatAlreadySaysMissing() =>
        Assert.Equal("what", Assert.Throws<ArgumentException>(() => Absence.Cannot("A gate", "admit", "missing value", "value")).ParamName);

    [Fact]
    public void Cannot_RefusesASubjectThatCannotStartASentence() =>
        Assert.Equal("subject", Assert.Throws<ArgumentException>(() => Absence.Cannot("the gate", "admit", "value", "value")).ParamName);
}
