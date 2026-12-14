using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli;

public class NameListTests
{
    [Theory]
    [InlineData("Ada", "Ada")]
    [InlineData("  Ada  ", "Ada")]
    [InlineData("Ada,Grace", "Ada and Grace")]
    [InlineData("Ada, Grace, Linus", "Ada, Grace and Linus")]
    [InlineData("Ada Lovelace,Grace Hopper", "Ada Lovelace and Grace Hopper")]
    public void TryPhrase_WordsTheNames(string typed, string expected)
    {
        Assert.True(NameList.TryPhrase(typed, out var phrase));
        Assert.Equal(expected, phrase);
    }

    [Theory]
    [InlineData("Ada,")]
    [InlineData("Ada,,Grace")]
    [InlineData(",")]
    public void TryPhrase_RefusesAnEmptyName(string typed) =>
        Assert.False(NameList.TryPhrase(typed, out _));

    [Fact]
    public void TryPhrase_RejectsNull() =>
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => NameList.TryPhrase(null!, out _)).ParamName);

    [Fact]
    public void TrySplit_ReturnsTheTrimmedNamesInOrder()
    {
        Assert.True(NameList.TrySplit(" Ada , Grace,Linus", out var names));
        Assert.Equal(["Ada", "Grace", "Linus"], names);
    }

    [Fact]
    public void TrySplit_RefusesAnEmptyName() =>
        Assert.False(NameList.TrySplit("Ada,,Grace", out _));

    [Fact]
    public void TrySplit_RejectsNull() =>
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => NameList.TrySplit(null!, out _)).ParamName);

    [Theory]
    [InlineData("Ada", "Ada")]
    [InlineData("Ada,Grace", "Ada and Grace")]
    [InlineData("A,B,C", "A, B and C")]
    public void Phrase_WordsTheNames(string typed, string expected)
    {
        NameList.TrySplit(typed, out var names);

        Assert.Equal(expected, NameList.Phrase(names));
    }

    [Fact]
    public void Phrase_RejectsNullAndEmpty()
    {
        Assert.Equal("names", Assert.Throws<ArgumentNullException>(() => NameList.Phrase(null!)).ParamName);
        Assert.Equal("conjunction", Assert.Throws<ArgumentNullException>(() => NameList.Phrase(["a", "b"], null!)).ParamName);
        Assert.Equal("names", Assert.Throws<ArgumentException>(() => NameList.Phrase([])).ParamName);
    }
}

public class NameListConjunctionTests
{
    [Theory]
    [InlineData("Ada, Grace, and Linus", "Ada,Grace,Linus")]
    [InlineData("Ada and Grace", "Ada,Grace")]
    [InlineData("Ada", "Ada")]
    public void Phrase_WithAnOxfordComma_OnlyAffectsThreeOrMoreNames(string expected, string csv) =>
        Assert.Equal(expected, NameList.Phrase(csv.Split(','), oxfordComma: true));

    [Fact]
    public void Phrase_WithAnOxfordCommaAndAConjunction_PutsTheCommaBeforeIt() =>
        Assert.Equal("A, B, & C", NameList.Phrase(["A", "B", "C"], "&", true));

    [Fact]
    public void Phrase_WithAConjunction_UsesItBeforeTheLastName() =>
        Assert.Equal("Ada, Grace y Linus", NameList.Phrase(["Ada", "Grace", "Linus"], "y"));

    [Fact]
    public void Phrase_WithTwoNames_JoinsThemWithTheConjunction() =>
        Assert.Equal("Ada or Grace", NameList.Phrase(["Ada", "Grace"], "or"));

    [Fact]
    public void Phrases_WordsTheNamesAFewAtATime() =>
        Assert.Equal(["a and b", "c and d", "e"], NameList.Phrases(["a", "b", "c", "d", "e"], 2));

    [Fact]
    public void Phrases_WithOneLine_IsThePhrase() =>
        Assert.Equal(["a, b and c"], NameList.Phrases(["a", "b", "c"], 3));

    [Fact]
    public void Phrases_UsesTheConjunctionAndOxfordCommaOnEachLine() =>
        Assert.Equal(["a, b, or c", "d"], NameList.Phrases(["a", "b", "c", "d"], 3, "or", true));

    [Fact]
    public void Phrases_Rejects()
    {
        Assert.Throws<ArgumentNullException>(() => NameList.Phrases(null!, 2));
        Assert.Throws<ArgumentException>(() => NameList.Phrases([], 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => NameList.Phrases(["a"], 0));
    }
}
