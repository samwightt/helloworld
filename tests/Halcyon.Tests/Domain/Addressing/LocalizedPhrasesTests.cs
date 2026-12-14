using Halcyon.Domain.Addressing;
using Xunit;

namespace Halcyon.Tests.Domain.Addressing;

public class LocalizedPhrasesTests
{
    private static LocalizedPhrases Sample() => new(2, new Dictionary<string, string[]>
    {
        ["spanish"] = ["uno", "dos"],
    });

    [Fact]
    public void TryFind_ByName_ReturnsThePhrase()
    {
        Assert.True(Sample().TryFind("spanish", 1, out var phrase));
        Assert.Equal("dos", phrase);
    }

    [Fact]
    public void TryFind_ByCode_ReturnsThePhrase()
    {
        Assert.True(Sample().TryFind("es", 0, out var phrase));
        Assert.Equal("uno", phrase);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("french")]
    [InlineData("klingon")]
    public void TryFind_WithoutPhrasesForTheLanguage_ReturnsFalse(string? language)
    {
        Assert.False(Sample().TryFind(language, 0, out var phrase));
        Assert.Equal(string.Empty, phrase);
    }

    [Fact]
    public void Covered_ListsTheLanguagesWithPhrases() =>
        Assert.Equal(["spanish"], Sample().Covered);

    [Fact]
    public void Constructor_WithWrongLength_Throws() =>
        Assert.Throws<ArgumentException>(() => new LocalizedPhrases(3, new Dictionary<string, string[]> { ["spanish"] = ["uno", "dos"] }));

    [Fact]
    public void Constructor_WithUnknownLanguage_Throws() =>
        Assert.Throws<ArgumentException>(() => new LocalizedPhrases(1, new Dictionary<string, string[]> { ["klingon"] = ["qapla"] }));

    [Fact]
    public void Constructor_WithNullTable_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new LocalizedPhrases(1, null!));
}
