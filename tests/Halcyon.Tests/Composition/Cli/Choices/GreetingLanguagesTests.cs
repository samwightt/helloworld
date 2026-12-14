using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingLanguagesTests
{
    [Fact]
    public void EveryListedName_HasAWord()
    {
        foreach (var name in GreetingLanguages.Names)
        {
            Assert.True(GreetingLanguages.TryFind(name, out var word), name);
            Assert.False(string.IsNullOrWhiteSpace(word), name);
        }
    }

    [Fact]
    public void English_IsTheDefaultSalutation()
    {
        Assert.True(GreetingLanguages.TryFind("english", out var word));
        Assert.Equal(Halcyon.Domain.Salutation.Hello.ToString(), word);
    }

    [Theory]
    [InlineData("lao", "\u0eaa\u0eb0\u0e9a\u0eb2\u0e8d\u0e94\u0eb5")]
    [InlineData("japanese", "\u3053\u3093\u306b\u3061\u306f")]
    [InlineData("russian", "\u041f\u0440\u0438\u0432\u0435\u0442")]
    [InlineData("hindi", "\u0928\u092e\u0938\u094d\u0924\u0947")]
    [InlineData("dutch", "Hallo")]
    [InlineData("swedish", "Hej")]
    [InlineData("polish", "Cze\u015b\u0107")]
    [InlineData("turkish", "Merhaba")]
    [InlineData("swahili", "Jambo")]
    [InlineData("greek", "\u0393\u03b5\u03b9\u03ac \u03c3\u03bf\u03c5")]
    [InlineData("arabic", "\u0645\u0631\u062d\u0628\u0627")]
    [InlineData("thai", "\u0e2a\u0e27\u0e31\u0e2a\u0e14\u0e35")]
    [InlineData("hebrew", "\u05e9\u05dc\u05d5\u05dd")]
    [InlineData("indonesian", "Halo")]
    public void TryFind_KnowsTheLaterLanguages(string name, string expected)
    {
        Assert.True(GreetingLanguages.TryFind(name, out var word));
        Assert.Equal(expected, word);
    }

    [Fact]
    public void Names_AreUniqueAndEnglishComesFirst()
    {
        Assert.Equal("english", GreetingLanguages.Names[0]);
        Assert.Equal(GreetingLanguages.Names.Count, GreetingLanguages.Names.Distinct().Count());
    }

    [Fact]
    public void EveryLanguage_HasALocaleCode()
    {
        var found = new List<string>();
        foreach (var code in new[] { "en", "es", "fr", "de", "it", "pt", "zh", "vi", "ko", "lo", "ja", "ru", "hi", "nl", "sv", "pl", "tr", "sw", "el", "ar", "th", "he", "id" })
        {
            Assert.True(GreetingLanguages.TryFindByLocale(code, out var name), code);
            found.Add(name);
        }

        Assert.Equal(GreetingLanguages.Names.OrderBy(name => name), found.OrderBy(name => name));
    }

    [Theory]
    [InlineData("fr_FR.UTF-8", "french")]
    [InlineData("pt-BR", "portuguese")]
    public void TryFindByLocale_ReadsTheLanguagePart(string locale, string expected)
    {
        Assert.True(GreetingLanguages.TryFindByLocale(locale, out var name));
        Assert.Equal(expected, name);
    }

    [Theory]
    [InlineData("C")]
    [InlineData("")]
    [InlineData("xx_YY")]
    public void TryFindByLocale_RefusesAnUnknownLocale(string locale) =>
        Assert.False(GreetingLanguages.TryFindByLocale(locale, out _));

    [Fact]
    public void TryFind_IgnoresCase()
    {
        Assert.True(GreetingLanguages.TryFind("FrEnCh", out var word));
        Assert.Equal("Bonjour", word);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingLanguages.TryFind("klingon", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => GreetingLanguages.TryFind(null!, out _)).ParamName);
}
