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
}
