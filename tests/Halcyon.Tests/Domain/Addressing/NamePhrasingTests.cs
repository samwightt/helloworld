using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NamePhrasingTests
{
    [Theory]
    [InlineData("Ada", "Ada")]
    [InlineData("Ada,Grace", "Ada and Grace")]
    [InlineData("A,B,C", "A, B and C")]
    [InlineData("Ada Lovelace,Grace Hopper", "Ada Lovelace and Grace Hopper")]
    public void Phrase_WordsTheNames(string csv, string expected) =>
        Assert.Equal(expected, NamePhrasing.Phrase(csv.Split(',')));

    [Theory]
    [InlineData("Ada, Grace, and Linus", "Ada,Grace,Linus")]
    [InlineData("Ada and Grace", "Ada,Grace")]
    [InlineData("Ada", "Ada")]
    public void Phrase_WithAnOxfordComma_OnlyAffectsThreeOrMoreNames(string expected, string csv) =>
        Assert.Equal(expected, NamePhrasing.Phrase(csv.Split(','), oxfordComma: true));

    [Fact]
    public void Phrase_UsesTheConjunction()
    {
        Assert.Equal("A, B, & C", NamePhrasing.Phrase(["A", "B", "C"], "&", true));
        Assert.Equal("Ada, Grace y Linus", NamePhrasing.Phrase(["Ada", "Grace", "Linus"], "y"));
        Assert.Equal("Ada or Grace", NamePhrasing.Phrase(["Ada", "Grace"], "or"));
    }

    [Fact]
    public void Phrase_RejectsNullAndEmpty()
    {
        Assert.Equal("names", Assert.Throws<ArgumentNullException>(() => NamePhrasing.Phrase(null!)).ParamName);
        Assert.Equal("conjunction", Assert.Throws<ArgumentNullException>(() => NamePhrasing.Phrase(["a", "b"], null!)).ParamName);
        Assert.Equal("names", Assert.Throws<ArgumentException>(() => NamePhrasing.Phrase([])).ParamName);
    }

    [Fact]
    public void Lines_WordsEachLineOfTheGrouping()
    {
        Assert.Equal(["a, b and c"], NamePhrasing.Lines(["a", "b", "c"], NameGrouping.Together));
        Assert.Equal(["a", "b"], NamePhrasing.Lines(["a", "b"], NameGrouping.Each));
        Assert.Equal(["a and b", "c and d", "e"], NamePhrasing.Lines(["a", "b", "c", "d", "e"], NameGrouping.PerLine(2)));
        Assert.Equal(["a, b, or c", "d"], NamePhrasing.Lines(["a", "b", "c", "d"], NameGrouping.PerLine(3), "or", true));
    }

    [Fact]
    public void Lines_Rejects()
    {
        Assert.Throws<ArgumentNullException>(() => NamePhrasing.Lines(null!, NameGrouping.Together));
        Assert.Throws<ArgumentNullException>(() => NamePhrasing.Lines(["a"], null!));
        Assert.Throws<ArgumentException>(() => NamePhrasing.Lines([], NameGrouping.Together));
    }
}
