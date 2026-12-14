using Halcyon.Domain.Text;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class LinePartsTests
{
    [Fact]
    public void Of_KeepsTheRawText()
    {
        var parts = LineParts.Of("a", "b");

        Assert.Equal("a", parts.First);
        Assert.Equal("b", parts.Second);
    }

    [Fact]
    public void Of_TakesTheTextOfDomainValues()
    {
        var parts = LineParts.Of(Salutation.Hello, Recipient.World);

        Assert.Equal("Hello", parts.First);
        Assert.Equal("World", parts.Second);
    }

    [Fact]
    public void Of_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => LineParts.Of(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => LineParts.Of("a", null!));
        Assert.Throws<ArgumentNullException>(() => LineParts.Of((NonBlankValue)null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => LineParts.Of(Salutation.Hello, (NonBlankValue)null!));
    }

    [Fact]
    public void FramedBy_PutsTheSeparatorBetweenAndTheTerminatorAfter() =>
        Assert.Equal("a-b?", LineParts.Of("a", "b").FramedBy(Framing.Of("-", "?")));

    [Fact]
    public void FramedBy_RejectsANullFraming() =>
        Assert.Throws<ArgumentNullException>(() => LineParts.Of("a", "b").FramedBy(null!));

    [Fact]
    public void PunctuatedLine_FromPartsIsFramedByItsFraming() =>
        Assert.Equal("Hello, World!", PunctuatedLine.Of(LineParts.Of("Hello", "World"), Framing.Standard()).Text);

    [Fact]
    public void Of_RefusesUnprintableAndOverlongRawParts()
    {
        Assert.Throws<ArgumentException>(() => LineParts.Of("a\u001bb", "c"));
        Assert.Throws<ArgumentException>(() => LineParts.Of("a", "\u202e"));
        Assert.Throws<ArgumentException>(() => LineParts.Of(new string('x', 201), "b"));
        Assert.Equal(200, LineParts.Of("a", new string('x', 200)).Second.Length);
    }

    [Fact]
    public void Of_SaysWhichPartIsMissing()
    {
        var first = Assert.Throws<ArgumentNullException>(() => LineParts.Of(null!, new Recipient("World")));
        var second = Assert.Throws<ArgumentNullException>(() => LineParts.Of(Salutation.Hello, null!));

        Assert.Equal("first", first.ParamName);
        Assert.Contains("the first part is missing", first.Message);
        Assert.Equal("second", second.ParamName);
        Assert.Contains("the second part is missing", second.Message);
    }
}
