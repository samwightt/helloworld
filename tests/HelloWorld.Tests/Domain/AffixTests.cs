using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class AffixTests
{
    [Fact]
    public void Text_IsTheGivenText() => Assert.Equal(", ", new Affix(", ").Text);

    [Fact]
    public void Constructor_AcceptsEmptyText() => Assert.Equal(string.Empty, new Affix("").Text);

    [Fact]
    public void Constructor_RejectsNull() => Assert.Throws<ArgumentNullException>(() => new Affix(null!));

    [Fact]
    public void Between_PutsTheAffixInTheMiddle() => Assert.Equal("Hello, World", new Affix(", ").Between("Hello", "World"));

    [Fact]
    public void Between_RejectsNullPieces()
    {
        var affix = new Affix(",");

        Assert.Throws<ArgumentNullException>(() => affix.Between(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => affix.Between("a", null!));
    }

    [Fact]
    public void After_AppendsTheAffix() => Assert.Equal("Hi!", new Affix("!").After("Hi"));

    [Fact]
    public void After_RejectsNull() => Assert.Throws<ArgumentNullException>(() => new Affix("!").After(null!));

    [Fact]
    public void Affixes_WithTheSameTextAreEqual() => Assert.Equal(new Affix("!"), new Affix("!"));

    [Fact]
    public void ToString_IsTheText() => Assert.Equal("!", new Affix("!").ToString());
}
