using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class WeekdaysTests
{
    [Fact]
    public void Names_RunFromMondayToSunday()
    {
        Assert.Equal(7, Weekdays.Names.Count);
        Assert.Equal("monday", Weekdays.Names[0]);
        Assert.Equal("sunday", Weekdays.Names[6]);
    }

    [Fact]
    public void TryFind_BuildsTheOpeningWordsForEveryDay()
    {
        foreach (var name in Weekdays.Names)
        {
            Assert.True(Weekdays.TryFind(name, out var words), name);
            Assert.Equal("Happy " + char.ToUpperInvariant(name[0]) + name[1..], words);
        }
    }

    [Fact]
    public void TryFind_IgnoresCaseAndSurroundingSpace()
    {
        Assert.True(Weekdays.TryFind(" FrIdAy ", out var words));
        Assert.Equal("Happy Friday", words);
    }

    [Fact]
    public void TryFind_RefusesUnknownNamesAndNull()
    {
        Assert.False(Weekdays.TryFind("funday", out _));
        Assert.Throws<ArgumentNullException>(() => Weekdays.TryFind(null!, out _));
    }

    [Theory]
    [InlineData("2026-12-25", "Happy Friday")]
    [InlineData(" 2026-12-14 ", "Happy Monday")]
    [InlineData("2024-02-29", "Happy Thursday")]
    public void TryFind_ReadsADateAsItsDayOfTheWeek(string date, string expected)
    {
        Assert.True(Weekdays.TryFind(date, out var words));
        Assert.Equal(expected, words);
    }

    [Theory]
    [InlineData("2026-02-30")]
    [InlineData("25-12-2026")]
    [InlineData("2026-12")]
    public void TryFind_RejectsAnInvalidDate(string date) =>
        Assert.False(Weekdays.TryFind(date, out _));

    [Theory]
    [InlineData("friday", "french", "Bon vendredi")]
    [InlineData("monday", "FR", "Bon lundi")]
    [InlineData("friday", "de", "Sch\u00f6nen Freitag")]
    [InlineData("wednesday", "spanish", "Feliz mi\u00e9rcoles")]
    [InlineData("sunday", "italian", "Buona domenica")]
    [InlineData("saturday", "pt", "Bom s\u00e1bado")]
    [InlineData("2026-12-25", "french", "Bon vendredi")]
    [InlineData("friday", "japanese", "Happy Friday")]
    [InlineData("friday", "klingon", "Happy Friday")]
    [InlineData("friday", null, "Happy Friday")]
    public void TryFind_InALanguage_UsesItsWordsOrFallsBackToEnglish(string day, string? language, string expected)
    {
        Assert.True(Weekdays.TryFind(day, language, out var words));
        Assert.Equal(expected, words);
    }

    [Fact]
    public void TryFind_InALanguage_RefusesAnUnknownDay() =>
        Assert.False(Weekdays.TryFind("funday", "french", out _));

    [Theory]
    [InlineData("monday", "dutch", "Fijne maandag")]
    [InlineData("saturday", "swedish", "Trevlig l\u00f6rdag")]
    [InlineData("thursday", "sr", "Sre\u0107an \u010detvrtak")]
    [InlineData("wednesday", "ru", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u0441\u0440\u0435\u0434\u044b")]
    [InlineData("thursday", "sl", "Lep \u010detrtek")]
    [InlineData("saturday", "cs", "Hezkou sobotu")]
    [InlineData("saturday", "no", "God l\u00f8rdag")]
    [InlineData("thursday", "hr", "Sretan \u010detvrtak")]
    [InlineData("friday", "bg", "\u0425\u0443\u0431\u0430\u0432 \u043f\u0435\u0442\u044a\u043a")]
    [InlineData("tuesday", "is", "G\u00f3\u00f0an \u00feri\u00f0judag")]
    [InlineData("wednesday", "sk", "Pekn\u00e1 streda")]
    [InlineData("thursday", "ca", "Bon dijous")]
    [InlineData("sunday", "da", "Dejlig s\u00f8ndag")]
    [InlineData("friday", "hu", "Kellemes p\u00e9ntek\u0065t")]
    [InlineData("wednesday", "fi", "Hyv\u00e4\u00e4 keskiviikkoa")]
    [InlineData("friday", "af", "Lekker Vrydag")]
    [InlineData("thursday", "tl", "Maligayang Huwebes")]
    [InlineData("wednesday", "gl", "Feliz m\u00e9rcores")]
    [InlineData("thursday", "eo", "Bonan \u0135a\u016ddon")]
    [InlineData("friday", "ms", "Selamat hari Jumaat")]
    [InlineData("sunday", "mr", "\u0936\u0941\u092d \u0930\u0935\u093f\u0935\u093e\u0930")]
    [InlineData("saturday", "kn", "\u0cb6\u0cc1\u0cad \u0cb6\u0ca8\u0cbf\u0cb5\u0cbe\u0cb0")]
    [InlineData("tuesday", "gu", "\u0ab6\u0ac1\u0aad \u0aae\u0a82\u0a97\u0ab3\u0ab5\u0abe\u0ab0")]
    [InlineData("sunday", "pa", "\u0a38\u0a3c\u0a41\u0a2d \u0a10\u0a24\u0a35\u0a3e\u0a30")]
    [InlineData("friday", "ml", "\u0d36\u0d41\u0d2d \u0d35\u0d46\u0d33\u0d4d\u0d33\u0d3f")]
    [InlineData("monday", "km", "\u179f\u17bd\u179f\u17d2\u178f\u17b8\u1790\u17d2\u1784\u17c3\u1785\u17d0\u1793\u17d2\u1791")]
    [InlineData("saturday", "my", "\u1019\u1004\u103a\u1039\u1002\u101c\u102c\u1005\u1014\u1031\u1014\u1031\u1037\u1015\u102b")]
    [InlineData("friday", "te", "\u0c36\u0c41\u0c2d \u0c36\u0c41\u0c15\u0c4d\u0c30\u0c35\u0c3e\u0c30\u0c02")]
    [InlineData("monday", "telugu", "\u0c36\u0c41\u0c2d \u0c38\u0c4b\u0c2e\u0c35\u0c3e\u0c30\u0c02")]
    [InlineData("friday", "fa", "\u062c\u0645\u0639\u0647 \u0628\u062e\u06cc\u0631")]
    public void TryFind_InTheNewerLanguages_UsesTheLocalWords(string day, string language, string expected)
    {
        Assert.True(Weekdays.TryFind(day, language, out var words));
        Assert.Equal(expected, words);
    }

    [Fact]
    public void EveryLocalLanguage_HasAGreetingForEveryDay()
    {
        foreach (var language in new[] { "spanish", "french", "german", "italian", "portuguese", "dutch", "swedish", "hungarian", "danish", "catalan", "slovak", "icelandic", "bulgarian", "croatian", "czech", "norwegian", "slovenian", "russian", "serbian", "finnish", "afrikaans", "tagalog", "galician", "persian", "esperanto", "malay", "telugu", "marathi", "kannada", "gujarati", "punjabi", "malayalam", "khmer", "burmese" })
        {
            var greetings = Weekdays.Names.Select(day => { Assert.True(Weekdays.TryFind(day, language, out var words)); return words; }).ToArray();
            Assert.Equal(7, greetings.Distinct().Count());
            Assert.DoesNotContain(greetings, words => words.StartsWith("Happy"));
        }
    }

    [Fact]
    public void EveryPhrase_CanBeUsedAsASalutation()
    {
        foreach (var language in WeekdayPhrases.Table.Covered)
        {
            foreach (var day in Weekdays.Names)
            {
                Assert.True(Weekdays.TryFind(day, language, out var words));
                Assert.NotNull(new Salutation(words));
            }
        }
    }
}
