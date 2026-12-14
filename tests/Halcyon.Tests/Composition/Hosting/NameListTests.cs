using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Hosting;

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
}
