using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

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
}
