using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class PunctuationTests
{
    [Fact]
    public void Constructor_KeepsBothPieces()
    {
        var punctuation = new Punctuation(", ", "!");

        Assert.Equal(", ", punctuation.Separator);
        Assert.Equal("!", punctuation.Terminator);
    }

    [Fact]
    public void Constructor_AllowsEmptyPieces() =>
        Assert.Equal("", new Punctuation("", "").Separator);

    [Fact]
    public void Constructor_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new Punctuation(null!, "!"));
        Assert.Throws<ArgumentNullException>(() => new Punctuation(", ", null!));
    }

    [Fact]
    public void Punctuation_ComparesByValue() =>
        Assert.Equal(new Punctuation("a", "b"), new Punctuation("a", "b"));
}
