using Halcyon.Domain.Construction;

namespace Halcyon.Tests.Domain.Construction;

public class NeedsTests
{
    [Theory]
    [InlineData("layout", "a layout")]
    [InlineData("output", "an output")]
    [InlineData("Apple", "an Apple")]
    [InlineData("recipient", "a recipient")]
    public void WithArticle_ChoosesAOrAnByTheFirstLetter(string noun, string expected) =>
        Assert.Equal(expected, Needs.WithArticle(noun));

    [Fact]
    public void WithArticle_RefusesABlankNoun()
    {
        Assert.Throws<ArgumentException>(() => Needs.WithArticle(" "));
        Assert.Throws<ArgumentNullException>(() => Needs.WithArticle(null!));
    }

    [Fact]
    public void Listed_ReadsAsEnglishForOneTwoAndMany()
    {
        Assert.Equal("a", Needs.Listed(["a"]));
        Assert.Equal("a and b", Needs.Listed(["a", "b"]));
        Assert.Equal("a, b and c", Needs.Listed(["a", "b", "c"]));
        Assert.Equal("a, b, c and d", Needs.Listed(["a", "b", "c", "d"]));
    }

    [Fact]
    public void Listed_RefusesNothingToList()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Needs.Listed([]));
        Assert.Throws<ArgumentNullException>(() => Needs.Listed(null!));
    }

    [Fact]
    public void Of_WritesTheSentenceForTheSubject()
    {
        Assert.Equal("A greeting needs a salutation and a recipient.", Needs.Of("greeting", ["salutation", "recipient"]));
        Assert.Equal("A greeting writer needs an output.", Needs.Of("greeting writer", ["output"]));
        Assert.Equal("An adapter needs a plug, a socket and an owner.", Needs.Of("adapter", ["plug", "socket", "owner"]));
    }

    [Fact]
    public void Of_RefusesABlankSubjectNullNounsAndNoNouns()
    {
        Assert.Throws<ArgumentException>(() => Needs.Of("", ["x"]));
        Assert.Throws<ArgumentNullException>(() => Needs.Of("x", null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Needs.Of("x", []));
    }

    [Fact]
    public void Listed_NamesTheMissingPhrases()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Needs.Listed(null!));
        Assert.Equal("phrases", failure.ParamName);
        Assert.Contains("without the phrases to list", failure.Message);
    }

    [Fact]
    public void Of_NamesTheSubjectWhoseNounsAreMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Needs.Of("output", null!));
        Assert.Equal("nouns", failure.ParamName);
        Assert.Contains("what an output needs", failure.Message);
    }

    [Fact]
    public void BlankNouns_SaySoInTheOwnersWords()
    {
        Assert.Contains("A noun to put an article before cannot be blank, but was only white space", Assert.Throws<ArgumentException>(() => Needs.WithArticle(" ")).Message);
        Assert.Contains("The subject of a requirement cannot be blank, but was empty", Assert.Throws<ArgumentException>(() => Needs.Of("", ["a"])).Message);
    }

    [Fact]
    public void EmptyLists_SaySoInTheOwnersWords()
    {
        Assert.Contains("The phrases of a requirement must not be empty", Assert.Throws<ArgumentOutOfRangeException>(() => Needs.Listed([])).Message);
        Assert.Contains("The phrases of a requirement must not be empty", Assert.Throws<ArgumentOutOfRangeException>(() => Needs.Of("x", [])).Message);
    }
}
