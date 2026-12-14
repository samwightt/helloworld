using Halcyon.Domain.Text;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class PunctuatedLineTests
{
    private static readonly Framing Standard = Framing.Of(", ", "!");

    [Fact]
    public void Text_JoinsFirstSeparatorSecondAndTerminator()
    {
        Assert.Equal("Hello, World!", PunctuatedLine.Of("Hello", "World", Standard).Text);
    }

    [Fact]
    public void Text_WithEmptyAffixes_JustConcatenatesThePieces()
    {
        Assert.Equal("HelloWorld", PunctuatedLine.Of("Hello", "World", Framing.Of("", "")).Text);
    }

    [Fact]
    public void ToString_IsTheText()
    {
        Assert.Equal("Hi; Bob?", PunctuatedLine.Of("Hi", "Bob", Framing.Of("; ", "?")).ToString());
    }

    [Fact]
    public void Lines_WithTheSamePartsAreEqual()
    {
        Assert.Equal(PunctuatedLine.Of("a", "b", Standard), PunctuatedLine.Of("a", "b", Framing.Of(", ", "!")));
    }

    [Fact]
    public void Of_RejectsNullParts()
    {
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of(null!, "b", Standard));
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of("a", null!, Standard));
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of("a", "b", null!));
    }

    [Fact]
    public void ToGreetingText_HoldsTheFinishedLine()
    {
        var text = PunctuatedLine.Of("Hello", "World", Standard).ToGreetingText();

        Assert.Equal("Hello, World!", text.ToString());
    }

    [Fact]
    public void ToGreetingText_OfABlankLine_IsRejected() =>
        Assert.Throws<ArgumentException>(() => PunctuatedLine.Of(" ", "", Framing.Of("", "")).ToGreetingText());

    [Fact]
    public void ToGreetingText_OfABlankLine_SaysWhatTheLineWasMadeFromAndKeepsTheCause()
    {
        var failure = Assert.Throws<ArgumentException>(() => PunctuatedLine.Of(" ", "", Framing.Of("", "")).ToGreetingText());

        Assert.Contains("The line made from \"\" and \"\" with separator \"\" and terminator \"\" cannot be a greeting text:", failure.Message);
        Assert.IsType<ArgumentException>(failure.InnerException);
    }

    [Fact]
    public void Describe_NamesThePartsAndTheFraming() =>
        Assert.Equal("\"Hello\" and \"World\" with separator \", \" and terminator \"!\"", PunctuatedLine.Of("Hello", "World", Standard).Describe());

    [Fact]
    public void Describe_CutsLongPartsShortAndKeepsTheSpacesOfTheMarks()
    {
        var line = PunctuatedLine.Of(new string('a', 100), "b", Framing.Of(" - ", " !"));

        var described = line.Describe();

        Assert.Contains("…\" and \"b\" with separator \" - \" and terminator \" !\"", described);
        Assert.True(described.Length < 100);
    }
}

public class PunctuationLineOfTests
{
    [Fact]
    public void LineOf_FramesThePiecesWithTheSeparatorAndTerminator()
    {
        Assert.Equal("Hello, World!", Punctuation.Standard().LineOf("Hello", "World").Text);
    }

    [Fact]
    public void LineOf_EqualsALineBuiltFromTheSameAffixes()
    {
        Assert.Equal(PunctuatedLine.Of("a", "b", Framing.Of("-", ".")), new Punctuation("-", ".").LineOf("a", "b"));
    }

    [Fact]
    public void LineOf_RejectsNullPieces()
    {
        var punctuation = Punctuation.Standard();
        Assert.Throws<ArgumentNullException>(() => punctuation.LineOf(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => punctuation.LineOf("a", null!));
    }

    [Fact]
    public void LineOf_TypedValues_FramesTheirTexts() =>
        Assert.Equal("Howdy, Sam!", Punctuation.Standard().LineOf(new Salutation("Howdy"), new Recipient("Sam")).Text);

    [Fact]
    public void LineOf_TypedValues_EqualsTheLineOfTheirTexts() =>
        Assert.Equal(
            new Punctuation("-", ".").LineOf("Hello", "World"),
            new Punctuation("-", ".").LineOf(Salutation.Hello, Recipient.World));

    [Fact]
    public void LineOf_TypedValues_RejectsNull()
    {
        var punctuation = Punctuation.Standard();
        Assert.Throws<ArgumentNullException>(() => punctuation.LineOf((NonBlankValue)null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => punctuation.LineOf(Salutation.Hello, (NonBlankValue)null!));
    }
}
