using Halcyon.Domain.Addressing;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Domain.Addressing;

public class LanguagesTests
{
    [Fact]
    public void EveryListedName_HasAWord()
    {
        foreach (var name in Languages.Names)
        {
            Assert.True(Languages.TryFind(name, out var word), name);
            Assert.False(string.IsNullOrWhiteSpace(word), name);
        }
    }

    [Fact]
    public void English_IsTheDefaultSalutation()
    {
        Assert.True(Languages.TryFind("english", out var word));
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
    [InlineData("czech", "Ahoj")]
    [InlineData("finnish", "Hei")]
    [InlineData("norwegian", "Hei")]
    [InlineData("hungarian", "Szia")]
    [InlineData("danish", "Hej")]
    [InlineData("romanian", "Salut")]
    [InlineData("icelandic", "Hall\u00f3")]
    [InlineData("catalan", "Hola")]
    [InlineData("slovak", "Ahoj")]
    [InlineData("lithuanian", "Labas")]
    [InlineData("estonian", "Tere")]
    [InlineData("latvian", "Sveiki")]
    [InlineData("croatian", "Bok")]
    [InlineData("slovenian", "\u017divjo")]
    [InlineData("serbian", "Zdravo")]
    [InlineData("afrikaans", "Hallo")]
    [InlineData("tagalog", "Kumusta")]
    [InlineData("welsh", "Helo")]
    [InlineData("maltese", "Bon\u0121u")]
    [InlineData("basque", "Kaixo")]
    [InlineData("galician", "Ola")]
    [InlineData("esperanto", "Saluton")]
    [InlineData("armenian", "\u0532\u0561\u0580\u0565\u0582")]
    [InlineData("mongolian", "\u0421\u0430\u0439\u043d\u0020\u0443\u0443")]
    [InlineData("uzbek", "Salom")]
    [InlineData("nepali", "\u0928\u092e\u0938\u094d\u0924\u0947")]
    [InlineData("kazakh", "\u0421\u04d9\u043b\u0435\u043c")]
    [InlineData("bengali", "\u09a8\u09ae\u09b8\u09cd\u0995\u09be\u09b0")]
    [InlineData("tamil", "\u0bb5\u0ba3\u0b95\u0bcd\u0b95\u0bae\u0bcd")]
    [InlineData("urdu", "\u0627\u0644\u0633\u0644\u0627\u0645\u0020\u0639\u0644\u06cc\u06a9\u0645")]
    [InlineData("malay", "Salam")]
    [InlineData("amharic", "\u1230\u120b\u121d")]
    [InlineData("burmese", "\u1019\u1004\u103a\u1039\u1002\u101c\u102c\u1015\u102b")]
    [InlineData("khmer", "\u179f\u17bd\u179f\u17d2\u178f\u17b8")]
    [InlineData("sinhala", "\u0d86\u0dba\u0dd4\u0db6\u0ddd\u0dc0\u0db1\u0dca")]
    [InlineData("malayalam", "\u0d28\u0d2e\u0d38\u0d4d\u0d15\u0d3e\u0d30\u0d02")]
    [InlineData("punjabi", "\u0a38\u0a24 \u0a38\u0a4d\u0a30\u0a40 \u0a05\u0a15\u0a3e\u0a32")]
    [InlineData("gujarati", "\u0aa8\u0aae\u0ab8\u0acd\u0aa4\u0ac7")]
    [InlineData("kannada", "\u0ca8\u0cae\u0cb8\u0ccd\u0c95\u0cbe\u0cb0")]
    [InlineData("marathi", "\u0928\u092e\u0938\u094d\u0915\u093e\u0930")]
    [InlineData("telugu", "\u0c28\u0c2e\u0c38\u0c4d\u0c15\u0c3e\u0c30\u0c02")]
    [InlineData("georgian", "\u10d2\u10d0\u10db\u10d0\u10e0\u10ef\u10dd\u10d1\u10d0")]
    [InlineData("albanian", "P\u00ebrsh\u00ebndetje")]
    [InlineData("persian", "\u0633\u0644\u0627\u0645")]
    [InlineData("bulgarian", "\u0417\u0434\u0440\u0430\u0432\u0435\u0439")]
    public void TryFind_KnowsTheLaterLanguages(string name, string expected)
    {
        Assert.True(Languages.TryFind(name, out var word));
        Assert.Equal(expected, word);
    }

    [Theory]
    [InlineData("french", "french")]
    [InlineData("FR", "french")]
    [InlineData(" de ", "german")]
    public void TryFindName_FindsALanguageByNameOrCode(string typed, string expected)
    {
        Assert.True(Languages.TryFindName(typed, out var name));
        Assert.Equal(expected, name);
    }

    [Fact]
    public void TryFindName_RefusesUnknownAndNull()
    {
        Assert.False(Languages.TryFindName("klingon", out var name));
        Assert.Equal("", name);
        Assert.Throws<ArgumentNullException>(() => Languages.TryFindName(null!, out _));
    }

    [Fact]
    public void Names_AreUniqueAndEnglishComesFirst()
    {
        Assert.Equal("english", Languages.Names[0]);
        Assert.Equal(Languages.Names.Count, Languages.Names.Distinct().Count());
    }

    [Fact]
    public void EveryLanguage_HasALocaleCode()
    {
        var found = new List<string>();
        foreach (var code in new[] { "en", "es", "fr", "de", "it", "pt", "zh", "vi", "ko", "lo", "ja", "ru", "hi", "nl", "sv", "pl", "tr", "sw", "el", "ar", "th", "he", "id", "cs", "fi", "no", "hu", "da", "ro", "is", "ca", "sk", "bg", "lt", "et", "lv", "hr", "sl", "sr", "af", "tl", "cy", "mt", "eu", "gl", "fa", "eo", "sq", "ka", "hy", "mn", "uz", "ne", "kk", "bn", "ta", "ur", "ms", "am", "te", "mr", "kn", "gu", "pa", "ml", "si", "km", "my" })
        {
            Assert.True(Languages.TryFindByLocale(code, out var name), code);
            found.Add(name);
        }

        Assert.Equal(Languages.Names.OrderBy(name => name), found.OrderBy(name => name));
    }

    [Theory]
    [InlineData("fr_FR.UTF-8", "french")]
    [InlineData("pt-BR", "portuguese")]
    public void TryFindByLocale_ReadsTheLanguagePart(string locale, string expected)
    {
        Assert.True(Languages.TryFindByLocale(locale, out var name));
        Assert.Equal(expected, name);
    }

    [Theory]
    [InlineData("C")]
    [InlineData("")]
    [InlineData("xx_YY")]
    public void TryFindByLocale_RefusesAnUnknownLocale(string locale) =>
        Assert.False(Languages.TryFindByLocale(locale, out _));

    [Fact]
    public void TryFind_IgnoresCase()
    {
        Assert.True(Languages.TryFind("FrEnCh", out var word));
        Assert.Equal("Bonjour", word);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(Languages.TryFind("klingon", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("nameOrCode", Assert.Throws<ArgumentNullException>(() => Languages.TryFind(null!, out _)).ParamName);

    [Theory]
    [InlineData("fr", "Bonjour")]
    [InlineData("FR", "Bonjour")]
    [InlineData(" ja ", "\u3053\u3093\u306b\u3061\u306f")]
    [InlineData("en", "Hello")]
    public void TryFind_AcceptsATwoLetterCode(string code, string expected)
    {
        Assert.True(Languages.TryFind(code, out var word));
        Assert.Equal(expected, word);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownCode() =>
        Assert.False(Languages.TryFind("xx", out _));

    [Fact]
    public void TryFindByLocale_RejectsNull() =>
        Assert.Equal("locale", Assert.Throws<ArgumentNullException>(() => Languages.TryFindByLocale(null!, out _)).ParamName);

    [Fact]
    public void CodeLines_PairEveryLanguageWithItsCodeInOrder()
    {
        Assert.Equal(Languages.Names.Count, Languages.CodeLines.Count);
        for (var index = 0; index < Languages.Names.Count; index++)
        {
            var code = Languages.CodeLines[index][..2];
            Assert.Equal($"{code} = {Languages.Names[index]}", Languages.CodeLines[index]);
            Assert.True(Languages.TryFind(code, out _), code);
        }
    }

    [Theory]
    [InlineData("english", "and")]
    [InlineData("french", "et")]
    [InlineData("FR", "et")]
    [InlineData("spanish", "y")]
    [InlineData("german", "und")]
    [InlineData("czech", "a")]
    [InlineData("fi", "ja")]
    [InlineData("norwegian", "og")]
    [InlineData("hu", "\u00e9s")]
    [InlineData("da", "og")]
    [InlineData("ro", "\u0219i")]
    [InlineData("is", "og")]
    [InlineData("ca", "i")]
    [InlineData("sk", "a")]
    [InlineData("lt", "ir")]
    [InlineData("et", "ja")]
    [InlineData("lv", "un")]
    [InlineData("hr", "i")]
    [InlineData("sl", "in")]
    [InlineData("sr", "i")]
    [InlineData("af", "en")]
    [InlineData("tl", "at")]
    [InlineData("cy", "a")]
    [InlineData("mt", "u")]
    [InlineData("eu", "eta")]
    [InlineData("gl", "e")]
    [InlineData("eo", "kaj")]
    [InlineData("hy", "\u0587")]
    [InlineData("mn", "\u0431\u0430")]
    [InlineData("uz", "va")]
    [InlineData("ne", "\u0930")]
    [InlineData("kk", "\u0436\u04d9\u043d\u0435")]
    [InlineData("bn", "\u098f\u09ac\u0982")]
    [InlineData("ta", "\u0bae\u0bb1\u0bcd\u0bb1\u0bc1\u0bae\u0bcd")]
    [InlineData("ur", "\u0627\u0648\u0631")]
    [InlineData("ms", "dan")]
    [InlineData("am", "\u12a5\u1293")]
    [InlineData("my", "\u1014\u103e\u1004\u1037\u103a")]
    [InlineData("km", "\u1793\u17b7\u1784")]
    [InlineData("si", "\u0dc3\u0dc4")]
    [InlineData("ml", "\u0d12\u0d2a\u0d4d\u0d2a\u0d02")]
    [InlineData("pa", "\u0a05\u0a24\u0a47")]
    [InlineData("gu", "\u0a85\u0aa8\u0ac7")]
    [InlineData("kn", "\u0cae\u0ca4\u0ccd\u0ca4\u0cc1")]
    [InlineData("mr", "\u0906\u0923\u093f")]
    [InlineData("te", "\u0c2e\u0c30\u0c3f\u0c2f\u0c41")]
    [InlineData("ka", "\u10d3\u10d0")]
    [InlineData("sq", "dhe")]
    [InlineData("fa", "\u0648")]
    [InlineData("bg", "\u0438")]
    public void TryFindConjunction_FindsTheWordForAnd(string language, string expected)
    {
        Assert.True(Languages.TryFindConjunction(language, out var conjunction));
        Assert.Equal(expected, conjunction);
    }

    [Fact]
    public void TryFindConjunction_EveryLanguageHasOneAndRefusesUnknownAndNull()
    {
        foreach (var name in Languages.Names)
        {
            Assert.True(Languages.TryFindConjunction(name, out var conjunction), name);
            Assert.NotEmpty(conjunction);
        }

        Assert.False(Languages.TryFindConjunction("klingon", out _));
        Assert.Throws<ArgumentNullException>(() => Languages.TryFindConjunction(null!, out _));
    }
}
