using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class DayPartsTests
{
    [Theory]
    [InlineData(0, "night")]
    [InlineData(4, "night")]
    [InlineData(5, "morning")]
    [InlineData(11, "morning")]
    [InlineData(12, "afternoon")]
    [InlineData(16, "afternoon")]
    [InlineData(17, "evening")]
    [InlineData(20, "evening")]
    [InlineData(21, "night")]
    [InlineData(23, "night")]
    public void At_NamesThePartOfTheDay(int hour, string part) =>
        Assert.Equal(part, DayParts.At(hour));

    [Theory]
    [InlineData(-1)]
    [InlineData(24)]
    public void At_RefusesAnHourOutsideTheDay(int hour) =>
        Assert.Equal("hour", Assert.Throws<ArgumentOutOfRangeException>(() => DayParts.At(hour)).ParamName);

    [Fact]
    public void EveryHour_LandsOnAListedPart()
    {
        for (var hour = 0; hour < 24; hour++)
        {
            Assert.Contains(DayParts.At(hour), DayParts.Names);
        }
    }

    [Fact]
    public void EveryListedName_HasWords()
    {
        foreach (var name in DayParts.Names)
        {
            Assert.True(DayParts.TryFind(name, out var words), name);
            Assert.StartsWith("Good ", words);
        }
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(DayParts.TryFind("midday", out _));

    [Theory]
    [InlineData("14", 14)]
    [InlineData("0", 0)]
    [InlineData("23", 23)]
    [InlineData("2pm", 14)]
    [InlineData("2 PM", 14)]
    [InlineData("12pm", 12)]
    [InlineData("12am", 0)]
    [InlineData("1am", 1)]
    [InlineData("11pm", 23)]
    [InlineData(" 9am ", 9)]
    public void TryParseHour_ReadsBothClocks(string text, int expected)
    {
        Assert.True(DayParts.TryParseHour(text, out var hour));
        Assert.Equal(expected, hour);
    }

    [Theory]
    [InlineData("24")]
    [InlineData("-1")]
    [InlineData("")]
    [InlineData("noon")]
    [InlineData("0am")]
    [InlineData("13pm")]
    [InlineData("pm")]
    [InlineData("2:30")]
    public void TryParseHour_RefusesAnythingElse(string text) =>
        Assert.False(DayParts.TryParseHour(text, out _));

    [Fact]
    public void TryParseHour_RejectsNull() =>
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => DayParts.TryParseHour(null!, out _)).ParamName);

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => DayParts.TryFind(null!, out _)).ParamName);

    [Theory]
    [InlineData("morning", "french", "Bonjour")]
    [InlineData("evening", "FR", "Bonsoir")]
    [InlineData("night", "spanish", "Buenas noches")]
    [InlineData("afternoon", "de", "Guten Tag")]
    [InlineData("evening", "italian", "Buonasera")]
    [InlineData("night", "pt", "Boa noite")]
    [InlineData("night", "nl", "Goedenacht")]
    [InlineData("evening", "sv", "God kv\u00e4ll")]
    [InlineData("morning", "indonesian", "Selamat pagi")]
    [InlineData("morning", "tr", "G\u00fcnayd\u0131n")]
    [InlineData("afternoon", "czech", "Dobr\u00e9 odpoledne")]
    [InlineData("morning", "japanese", "Good morning")]
    [InlineData("morning", "klingon", "Good morning")]
    [InlineData("morning", null, "Good morning")]
    public void TryFind_InALanguage_UsesItsOwnWordsOrFallsBackToEnglish(string part, string? language, string expected)
    {
        Assert.True(DayParts.TryFind(part, language, out var words));
        Assert.Equal(expected, words);
    }

    [Theory]
    [InlineData("morning", "J\u00f3 reggelt")]
    [InlineData("night", "J\u00f3 \u00e9jszak\u00e1t")]
    public void TryFind_InHungarian_UsesTheLocalWords(string part, string expected)
    {
        Assert.True(DayParts.TryFind(part, "hungarian", out var words));
        Assert.Equal(expected, words);
    }

    [Fact]
    public void TryFind_InSerbian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("evening", "sr", out var words));
        Assert.Equal("Dobro ve\u010de", words);
    }

    [Fact]
    public void TryFind_InSlovenian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "sl", out var words));
        Assert.Equal("Lahko no\u010d", words);
    }

    [Fact]
    public void TryFind_InCroatian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "hr", out var words));
        Assert.Equal("Laku no\u0107", words);
    }

    [Fact]
    public void TryFind_InLatvian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "lv", out var words));
        Assert.Equal("Labr\u012bt", words);
    }

    [Fact]
    public void TryFind_InEstonian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "et", out var words));
        Assert.Equal("Head \u00f6\u00f6d", words);
    }

    [Fact]
    public void TryFind_InLithuanian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "lt", out var words));
        Assert.Equal("Labas rytas", words);
    }

    [Fact]
    public void TryFind_InBulgarian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "bg", out var words));
        Assert.Equal("\u041b\u0435\u043a\u0430 \u043d\u043e\u0449", words);
    }

    [Fact]
    public void TryFind_InSlovak_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "sk", out var words));
        Assert.Equal("Dobr\u00fa noc", words);
    }

    [Fact]
    public void TryFind_InCatalan_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("evening", "ca", out var words));
        Assert.Equal("Bon vespre", words);
    }

    [Fact]
    public void TryFind_InIcelandic_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "is", out var words));
        Assert.Equal("G\u00f3\u00f0a n\u00f3tt", words);
    }

    [Fact]
    public void TryFind_InRomanian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "ro", out var words));
        Assert.Equal("Bun\u0103 diminea\u021ba", words);
    }

    [Fact]
    public void TryFind_InDanish_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("evening", "da", out var words));
        Assert.Equal("God aften", words);
    }

    [Fact]
    public void TryFind_InAfrikaans_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "af", out var words));
        Assert.Equal("Goeie m\u00f4re", words);
    }

    [Fact]
    public void TryFind_InWelsh_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("evening", "cy", out var words));
        Assert.Equal("Noswaith dda", words);
    }

    [Fact]
    public void TryFind_InBasque_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "eu", out var words));
        Assert.Equal("Gabon", words);
    }

    [Fact]
    public void TryFind_InEsperanto_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("afternoon", "eo", out var words));
        Assert.Equal("Bonan posttagmezon", words);
    }

    [Fact]
    public void TryFind_InGeorgian_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "ka", out var words));
        Assert.Equal("\u10d3\u10d8\u10da\u10d0 \u10db\u10e8\u10d5\u10d8\u10d3\u10dd\u10d1\u10d8\u10e1\u10d0", words);
    }

    [Fact]
    public void TryFind_InUzbek_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("evening", "uz", out var words));
        Assert.Equal("Xayrli kech", words);
    }

    [Fact]
    public void TryFind_InKazakh_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "kk", out var words));
        Assert.Equal("\u049a\u0430\u0439\u044b\u0440\u043b\u044b \u0442\u0430\u04a3", words);
    }

    [Fact]
    public void TryFind_InBengali_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("morning", "bn", out var words));
        Assert.Equal("\u09b8\u09c1\u09aa\u09cd\u09b0\u09ad\u09be\u09a4", words);
    }

    [Fact]
    public void TryFind_InBurmese_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "my", out var words));
        Assert.Equal("\u1019\u1004\u103a\u1039\u1002\u101c\u102c\u100a\u1015\u102b", words);
    }

    [Fact]
    public void TryFind_InKhmer_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "km", out var words));
        Assert.Equal("\u179a\u17b6\u178f\u17d2\u179a\u17b8\u179f\u17bd\u179f\u17d2\u178f\u17b8", words);
    }

    [Fact]
    public void TryFind_InSinhala_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "si", out var words));
        Assert.Equal("\u0dc3\u0dd4\u0db7 \u0dbb\u0dd0\u0dba\u0d9a\u0dca", words);
    }

    [Fact]
    public void TryFind_InMalayalam_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "ml", out var words));
        Assert.Equal("\u0d36\u0d41\u0d2d \u0d30\u0d3e\u0d24\u0d4d\u0d30\u0d3f", words);
    }

    [Fact]
    public void TryFind_InPunjabi_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "pa", out var words));
        Assert.Equal("\u0a38\u0a3c\u0a41\u0a2d \u0a30\u0a3e\u0a24", words);
    }

    [Fact]
    public void TryFind_InGujarati_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "gu", out var words));
        Assert.Equal("\u0ab6\u0ac1\u0aad \u0ab0\u0abe\u0aa4\u0acd\u0ab0\u0abf", words);
    }

    [Fact]
    public void TryFind_InKannada_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "kn", out var words));
        Assert.Equal("\u0cb6\u0cc1\u0cad \u0cb0\u0cbe\u0ca4\u0ccd\u0cb0\u0cbf", words);
    }

    [Fact]
    public void TryFind_InMarathi_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "mr", out var words));
        Assert.Equal("\u0936\u0941\u092d \u0930\u093e\u0924\u094d\u0930\u0940", words);
    }

    [Fact]
    public void TryFind_InTelugu_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "te", out var words));
        Assert.Equal("\u0c36\u0c41\u0c2d \u0c30\u0c3e\u0c24\u0c4d\u0c30\u0c3f", words);
    }

    [Fact]
    public void TryFind_InMalay_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("night", "ms", out var words));
        Assert.Equal("Selamat malam", words);
    }

    [Fact]
    public void TryFind_InTagalog_UsesTheLocalWords()
    {
        Assert.True(DayParts.TryFind("evening", "tl", out var words));
        Assert.Equal("Magandang hapon", words);
    }

    [Fact]
    public void TryFind_InALanguage_RefusesAnUnknownPart() =>
        Assert.False(DayParts.TryFind("dusk", "french", out _));

    [Fact]
    public void EveryLocalLanguage_HasAWordForEveryPart()
    {
        foreach (var language in new[] { "spanish", "french", "german", "italian", "portuguese", "dutch", "swedish", "norwegian", "finnish", "czech", "russian", "indonesian", "turkish", "hungarian", "danish", "romanian", "icelandic", "catalan", "slovak", "bulgarian", "lithuanian", "estonian", "latvian", "croatian", "slovenian", "serbian", "afrikaans", "welsh", "basque", "esperanto", "georgian", "uzbek", "kazakh", "bengali", "malay", "tagalog", "telugu", "marathi", "kannada", "gujarati", "punjabi", "malayalam", "sinhala", "khmer", "burmese" })
        {
            foreach (var part in DayParts.Names)
            {
                Assert.True(DayParts.TryFind(part, language, out var words), language + " " + part);
                Assert.NotEmpty(words);
            }
        }
    }

    [Fact]
    public void EveryPhrase_CanBeUsedAsASalutation()
    {
        foreach (var language in DayPartPhrases.Table.Covered)
        {
            foreach (var part in DayParts.Names)
            {
                Assert.True(DayParts.TryFind(part, language, out var words));
                Assert.NotNull(new Salutation(words));
            }
        }
    }
}
