using Halcyon.Domain.Text;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class FramingTests
{
    [Fact]
    public void Frame_PutsTheSeparatorBetweenAndTheTerminatorAfter() =>
        Assert.Equal("Hello, World!", Framing.Of(", ", "!").Frame("Hello", "World"));

    [Fact]
    public void Frame_WithEmptyAffixes_ConcatenatesThePieces() =>
        Assert.Equal("ab", Framing.Of("", "").Frame("a", "b"));

    [Fact]
    public void Of_KeepsTheTwoAffixesInTheirRoles()
    {
        var framing = Framing.Of("-", ".");

        Assert.Equal("-", framing.Separator.Text);
        Assert.Equal(".", framing.Terminator.Text);
    }

    [Fact]
    public void Framings_CompareByTheirAffixes()
    {
        Assert.Equal(Framing.Of(", ", "!"), Framing.Of(", ", "!"));
        Assert.NotEqual(Framing.Of(", ", "!"), Framing.Of(", ", "?"));
    }

    [Fact]
    public void Of_RejectsNullAffixes()
    {
        Assert.Throws<ArgumentNullException>(() => Framing.Of(null!, "!"));
        Assert.Throws<ArgumentNullException>(() => Framing.Of(", ", null!));
    }

    [Fact]
    public void Frame_RejectsNullPieces()
    {
        var framing = Framing.Of(", ", "!");

        Assert.Throws<ArgumentNullException>(() => framing.Frame(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => framing.Frame("a", null!));
    }

    [Fact]
    public void Standard_IsACommaSpaceAndAnExclamationMark()
    {
        Assert.Equal(Framing.Of(", ", "!"), Framing.Standard());
        Assert.Equal("Hello, World!", Framing.Standard().Frame("Hello", "World"));
    }

    [Fact]
    public void Standard_IsWhatStandardPunctuationFrames()
    {
        var punctuation = Punctuation.Standard();

        Assert.Equal(Framing.Standard().Separator.Text, punctuation.Separator);
        Assert.Equal(Framing.Standard().Terminator.Text, punctuation.Terminator);
        Assert.Equal(punctuation, new Punctuation(", ", "!"));
    }

    [Fact]
    public void LineOf_FramesThePiecesLikeFrame()
    {
        var framing = Framing.Of("; ", "?");

        Assert.Equal(framing.Frame("Hi", "Bob"), framing.LineOf("Hi", "Bob").Text);
    }

    [Fact]
    public void LineOf_IsEqualToAPunctuatedLineBuiltDirectly()
    {
        var framing = Framing.Standard();

        Assert.Equal(PunctuatedLine.Of("Hello", "World", framing), framing.LineOf("Hello", "World"));
    }

    [Fact]
    public void LineOf_RejectsNullPieces()
    {
        Assert.Throws<ArgumentNullException>(() => Framing.Standard().LineOf(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => Framing.Standard().LineOf("x", null!));
    }

    [Fact]
    public void LineOf_TypedValues_FramesTheirText()
    {
        var line = Framing.Standard().LineOf(Salutation.Hello, Recipient.World);

        Assert.Equal("Hello, World!", line.Text);
    }

    [Fact]
    public void LineOf_TypedValues_MatchesTheTextOverload() =>
        Assert.Equal(Framing.Standard().LineOf("Hello", "World"), Framing.Standard().LineOf(Salutation.Hello, Recipient.World));

    [Fact]
    public void LineOf_TypedValues_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => Framing.Standard().LineOf((NonBlankValue)null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => Framing.Standard().LineOf(Salutation.Hello, (NonBlankValue)null!));
    }

    [Fact]
    public void Standard_IsBuiltFromTheStandardSeparatorAndTerminator()
    {
        var standard = Framing.Standard();

        Assert.Equal(Separator.CommaSpace(), standard.Separator);
        Assert.Equal(Terminator.ExclamationMark(), standard.Terminator);
        Assert.Equal(Framing.Of(", ", "!"), standard);
    }

    [Fact]
    public void LineFor_FramesTheSalutationThenTheRecipient() =>
        Assert.Equal("Hello, World!", Framing.Standard().LineFor(Greeting.HelloWorld).Text);

    [Fact]
    public void LineFor_UsesTheFramingsOwnAffixes() =>
        Assert.Equal("Hello-World?", Framing.Of("-", "?").LineFor(Greeting.HelloWorld).Text);

    [Fact]
    public void LineFor_RejectsANullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => Framing.Standard().LineFor(null!));

    [Fact]
    public void Frame_OfParts_FramesThePair() =>
        Assert.Equal("a-b?", Framing.Of("-", "?").Frame(LineParts.Of("a", "b")));

    [Fact]
    public void Frame_OfParts_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Framing.Standard().Frame((LineParts)null!));

    [Fact]
    public void LineFor_NamesTheFramingWhenTheGreetingIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Framing.Standard().LineFor(null!));

        Assert.Equal("greeting", failure.ParamName);
        Assert.Contains("There is no greeting to frame with the separator \", \" and terminator \"!\"", failure.Message);
    }
}
