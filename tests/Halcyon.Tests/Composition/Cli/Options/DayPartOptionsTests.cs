using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli.Options;

public class DayPartOptionsTests
{
    private static (bool Ok, string? Words, string? Problem) Read(params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = DayPartOptions.TryRead(values, out var words, out var problem);
        return (ok, words, problem);
    }

    [Fact]
    public void TryRead_WithNeitherOption_HasNoWords() =>
        Assert.Equal((true, (string?)null, (string?)null), Read());

    [Fact]
    public void TryRead_WithATimeOfDay_GivesItsWords() =>
        Assert.Equal("Good evening", Read("--time-of-day", "EVENING").Words);

    [Theory]
    [InlineData("0", "Good night")]
    [InlineData("4", "Good night")]
    [InlineData("5", "Good morning")]
    [InlineData("11", "Good morning")]
    [InlineData("12", "Good afternoon")]
    [InlineData("2pm", "Good afternoon")]
    [InlineData("9am", "Good morning")]
    [InlineData("12am", "Good night")]
    [InlineData("16", "Good afternoon")]
    [InlineData("17", "Good evening")]
    [InlineData("20", "Good evening")]
    [InlineData("21", "Good night")]
    [InlineData("23", "Good night")]
    public void TryRead_WithAnHour_GivesTheWordsOfThatPartOfTheDay(string hour, string expected) =>
        Assert.Equal(expected, Read("--at", hour).Words);

    [Fact]
    public void TryRead_WithBoth_LetsTheHourWin() =>
        Assert.Equal("Good morning", Read("--time-of-day", "night", "--at", "8").Words);

    [Theory]
    [InlineData("24")]
    [InlineData("-1")]
    [InlineData("noon")]
    public void TryRead_WithABadHour_IsAProblem(string hour) =>
        Assert.Equal($"--at needs an hour from 0 to 23 (or 1 to 12 with am or pm), not '{hour}'.", Read("--at", hour).Problem);

    [Fact]
    public void TryRead_WithAnUnknownTimeOfDay_ListsTheChoices() =>
        Assert.Equal("Unknown time of day 'dawn'. Choose one of: morning, afternoon, evening, night, auto.", Read("--time-of-day", "dawn").Problem);

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => DayPartOptions.TryRead(null!, out _, out _));

    [Fact]
    public void TryRead_WithALanguage_UsesItsDayPartWords()
    {
        Assert.Equal((true, (string?)"Bonsoir", (string?)null), Read("--language", "french", "--time-of-day", "evening"));
        Assert.Equal((true, (string?)"Guten Morgen", (string?)null), Read("--language", "de", "--at", "8"));
    }

    [Fact]
    public void TryRead_WithALanguageWithoutDayPartWords_FallsBackToEnglish() =>
        Assert.Equal((true, (string?)"Good evening", (string?)null), Read("--language", "japanese", "--time-of-day", "evening"));
}
