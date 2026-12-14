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
}
