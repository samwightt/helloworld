using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Tests.Domain.Patterns.Guarding;

public class AbsenceTests
{
    [Fact]
    public void Of_SaysWhatKindOfObjectWasRequired()
    {
        var failure = Absence.Of<string>("name");

        Assert.Equal("name", failure.ParamName);
        Assert.Contains("A String is required.", failure.Message);
    }

    [Fact]
    public void Of_WithAnOwner_SaysWhoNeededItAndWhichArgumentWasNull()
    {
        var failure = Absence.Of<TextWriter>("writer", typeof(StringReader));

        Assert.Equal("writer", failure.ParamName);
        Assert.Contains("A StringReader needs a TextWriter, and 'writer' was null.", failure.Message);
    }

    [Fact]
    public void Of_WithoutAnOwner_SaysTheOwnerIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Absence.Of<string>("name", null!));

        Assert.Equal("owner", failure.ParamName);
        Assert.Contains("owner that was not given", failure.Message);
    }

    [Fact]
    public void Of_ChoosesAOrAnByTheTypeName()
    {
        Assert.Contains("An IDisposable is required.", Absence.Of<IDisposable>("x").Message);
        Assert.Contains("An IDisposable needs a String, and 'x' was null.", Absence.Of<string>("x", typeof(IDisposable)).Message);
        Assert.Contains("A String needs an IDisposable, and 'x' was null.", Absence.Of<IDisposable>("x", typeof(string)).Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Of_WithAnOwnerButNoParameterName_DoesNotQuoteAnEmptyName(string? name)
    {
        var failure = Absence.Of<TextWriter>(name, typeof(StringReader));

        Assert.Equal("A StringReader needs a TextWriter.", failure.Message.Split(" (Parameter", 2)[0]);
    }

    [Fact]
    public void Asked_WordsWhoWasAskedWhatToDoAndWhatWasMissing()
    {
        var failure = Absence.Asked("The line sink", "to write", "line", "line");

        Assert.Equal("line", failure.ParamName);
        Assert.StartsWith("The line sink was asked to write a missing line.", failure.Message);
    }

    [Fact]
    public void Asked_AppendsTheDetailAndIgnoresAnEmptyOne()
    {
        Assert.StartsWith("A fanout was asked to run a missing action on each member.", Absence.Asked("A fanout", "to run", "action", "action", " on each member ").Message);
        Assert.StartsWith("A fanout was asked to run a missing action.", Absence.Asked("A fanout", "to run", "action", "action", "  ").Message);
    }

    [Theory]
    [InlineData("", "to x", "y", "p")]
    [InlineData("w", " ", "y", "p")]
    [InlineData("w", "to x", "", "p")]
    [InlineData("w", "to x", "y", " ")]
    public void Asked_RefusesABlankPart(string who, string asked, string what, string parameterName) =>
        Assert.Contains("cannot be blank", Assert.Throws<ArgumentException>(() => Absence.Asked(who, asked, what, parameterName)).Message);

    [Fact]
    public void Asked_CanNameTheCallerByItsType()
    {
        var failure = Absence.Asked(new StringReader(string.Empty), "to read", "line", "line");

        Assert.StartsWith("StringReader was asked to read a missing line.", failure.Message);
    }

    [Fact]
    public void Asked_RefusesAMissingCaller()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Absence.Asked((object)null!, "to read", "line", "line"));

        Assert.Equal("caller", failure.ParamName);
        Assert.Contains("cannot name a component that was not given", failure.Message);
    }

    [Theory]
    [InlineData("missing line")]
    [InlineData("  Missing line")]
    public void Asked_RefusesAThingThatAlreadySaysMissing(string what)
    {
        var failure = Assert.Throws<ArgumentException>(() => Absence.Asked("The sink", "to write", what, "line"));

        Assert.Equal("what", failure.ParamName);
        Assert.Contains("without the word \"missing\"", failure.Message);
    }

    [Fact]
    public void Asked_AllowsAThingThatOnlyContainsTheLetters() =>
        Assert.StartsWith("The sink was asked to read a missing missingness report.", Absence.Asked("The sink", "to read", "missingness report", "report").Message);

    [Fact]
    public void Needed_WordsWhatWasBeingDoneWhatItNeededAndWhichArgumentWasNull()
    {
        var failure = Absence.Needed("Squeezing a line", "the text", "text");

        Assert.Equal("text", failure.ParamName);
        Assert.StartsWith("Squeezing a line needs the text, and 'text' was null.", failure.Message);
    }

    [Fact]
    public void Needed_TrimsThePartsAndTheirFullStops() =>
        Assert.StartsWith("Squeezing a line needs the text, and 'text' was null.", Absence.Needed(" Squeezing a line. ", " the text.", " text ").Message);

    [Theory]
    [InlineData("", "the text", "text")]
    [InlineData("Squeezing", " ", "text")]
    [InlineData("Squeezing", "the text", "\t")]
    public void Needed_RefusesABlankPart(string doing, string needs, string parameterName) =>
        Assert.Contains("cannot be blank", Assert.Throws<ArgumentException>(() => Absence.Needed(doing, needs, parameterName)).Message);

    [Theory]
    [InlineData("needs the text")]
    [InlineData("  Needs the text")]
    public void Needed_RefusesAnAnswerThatAlreadySaysNeeds(string needs)
    {
        var failure = Assert.Throws<ArgumentException>(() => Absence.Needed("Squeezing", needs, "text"));

        Assert.Equal("needs", failure.ParamName);
        Assert.Contains("without the word \"needs\"", failure.Message);
    }

    [Fact]
    public void Without_WordsWhatCannotBeDoneAndWhatItNeedsFirst()
    {
        var failure = Absence.Without("A breach cannot be raised", "the offenders to list", "offenders");

        Assert.Equal("offenders", failure.ParamName);
        Assert.StartsWith("A breach cannot be raised without the offenders to list, and 'offenders' was null.", failure.Message);
    }

    [Fact]
    public void Without_TrimsThePartsAndTheirFullStops() =>
        Assert.StartsWith("A breach cannot be raised without the offenders, and 'x' was null.", Absence.Without(" A breach cannot be raised. ", " the offenders.", " x ").Message);

    [Theory]
    [InlineData("", "the offenders", "x")]
    [InlineData("A breach cannot be raised", " ", "x")]
    [InlineData("A breach cannot be raised", "the offenders", "")]
    public void Without_RefusesABlankPart(string cannot, string without, string parameterName) =>
        Assert.Contains("cannot be blank", Assert.Throws<ArgumentException>(() => Absence.Without(cannot, without, parameterName)).Message);

    [Fact]
    public void Without_RefusesASentenceThatDoesNotSayCannot()
    {
        var failure = Assert.Throws<ArgumentException>(() => Absence.Without("A breach is raised", "the offenders", "x"));

        Assert.Equal("cannot", failure.ParamName);
        Assert.Contains("with the word \"cannot\"", failure.Message);
    }
}
