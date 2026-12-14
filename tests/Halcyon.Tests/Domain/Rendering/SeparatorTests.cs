using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class SeparatorTests
{
    [Fact]
    public void Text_IsTheGivenText() => Assert.Equal(", ", new Separator(", ").Text);

    [Fact]
    public void Constructor_AcceptsEmptyText() => Assert.Equal(string.Empty, new Separator("").Text);

    [Fact]
    public void Constructor_RejectsNull() => Assert.Throws<ArgumentNullException>(() => new Separator(null!));

    [Fact]
    public void Join_PutsTheSeparatorInTheMiddle() => Assert.Equal("Hello, World", new Separator(", ").Join("Hello", "World"));

    [Fact]
    public void Join_RejectsNullPieces()
    {
        var separator = new Separator(",");

        Assert.Throws<ArgumentNullException>(() => separator.Join(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => separator.Join("a", null!));
    }

    [Fact]
    public void Separators_WithTheSameTextAreEqual() => Assert.Equal(new Separator("-"), new Separator("-"));

    [Fact]
    public void ToString_IsTheText() => Assert.Equal("-", new Separator("-").ToString());

    [Fact]
    public void CommaSpace_IsTheStandardText() => Assert.Equal(", ", Separator.CommaSpace().Text);

    [Fact]
    public void CommaSpace_EqualsOneBuiltFromThatText() => Assert.Equal(new Separator(", "), Separator.CommaSpace());

    [Fact]
    public void Join_NamesTheSeparatorAndTheMissingPart()
    {
        var before = Assert.Throws<ArgumentNullException>(() => Separator.CommaSpace().Join(null!, "x"));
        var after = Assert.Throws<ArgumentNullException>(() => Separator.CommaSpace().Join("x", null!));

        Assert.Equal("before", before.ParamName);
        Assert.Contains("A separator (\", \") cannot join a missing before.", before.Message);
        Assert.Equal("after", after.ParamName);
    }
}
