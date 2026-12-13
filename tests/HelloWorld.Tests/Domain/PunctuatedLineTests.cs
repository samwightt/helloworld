using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class PunctuatedLineTests
{
    private static readonly Affix Comma = new(", ");
    private static readonly Affix Bang = new("!");

    [Fact]
    public void Text_JoinsFirstSeparatorSecondAndTerminator()
    {
        Assert.Equal("Hello, World!", PunctuatedLine.Of("Hello", Comma, "World", Bang).Text);
    }

    [Fact]
    public void Text_WithEmptyAffixes_JustConcatenatesThePieces()
    {
        Assert.Equal("HelloWorld", PunctuatedLine.Of("Hello", new Affix(""), "World", new Affix("")).Text);
    }

    [Fact]
    public void ToString_IsTheText()
    {
        Assert.Equal("Hi; Bob?", PunctuatedLine.Of("Hi", new Affix("; "), "Bob", new Affix("?")).ToString());
    }

    [Fact]
    public void Lines_WithTheSamePartsAreEqual()
    {
        Assert.Equal(PunctuatedLine.Of("a", Comma, "b", Bang), PunctuatedLine.Of("a", new Affix(", "), "b", new Affix("!")));
    }

    [Fact]
    public void Of_RejectsNullParts()
    {
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of(null!, Comma, "b", Bang));
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of("a", null!, "b", Bang));
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of("a", Comma, null!, Bang));
        Assert.Throws<ArgumentNullException>(() => PunctuatedLine.Of("a", Comma, "b", null!));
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
        Assert.Equal(PunctuatedLine.Of("a", new Affix("-"), "b", new Affix(".")), new Punctuation("-", ".").LineOf("a", "b"));
    }

    [Fact]
    public void LineOf_RejectsNullPieces()
    {
        var punctuation = Punctuation.Standard();
        Assert.Throws<ArgumentNullException>(() => punctuation.LineOf(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => punctuation.LineOf("a", null!));
    }
}
