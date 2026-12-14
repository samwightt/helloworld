using Halcyon.Domain.Text.Spelling;

namespace Halcyon.Tests.Domain.Text.Spelling;

public class SpellCheckerTests
{
    private static readonly SpellChecker Checker = new(["the", "cat", "sat", "on", "mat", "cart", "can't", "Hello", "hat"]);

    [Fact]
    public void Check_OfCorrectTextFindsNothing() => Assert.Empty(Checker.Check("The cat sat on the mat.\nCan't hello?", 3));

    [Fact]
    public void Check_ReportsPositionsAndSuggestions()
    {
        var result = Checker.Check("the cat\nsat on teh mat", 3);

        var only = Assert.Single(result);
        Assert.Equal(2, only.Line);
        Assert.Equal(8, only.Column);
        Assert.Equal("teh", only.Word);
        Assert.Contains("the", only.Suggestions);
    }

    [Fact]
    public void Check_RanksNearestFirstAndAlphabeticallyAmongEquals() =>
        Assert.Equal(["cat", "hat", "mat"], Checker.Check("zat", 3)[0].Suggestions.Take(3).Order());

    [Fact]
    public void Check_LimitsTheSuggestionCountAndCanOmitThem()
    {
        Assert.Single(Checker.Check("cut", 1)[0].Suggestions);
        Assert.Empty(Checker.Check("cut", 0)[0].Suggestions);
    }

    [Fact]
    public void Check_KeepsTheWordsCapitalisationStyleInSuggestions()
    {
        Assert.Equal("The", Checker.Check("Teh", 1)[0].Suggestions[0]);
        Assert.Equal("THE", Checker.Check("TEH", 1)[0].Suggestions[0]);
        Assert.Equal("the", Checker.Check("teh", 1)[0].Suggestions[0]);
    }

    [Fact]
    public void Check_SkipsSingleLettersAndNumbersAndMatchesCaseInsensitively() =>
        Assert.Empty(Checker.Check("a THE Cat 42 hello", 3));

    [Fact]
    public void Check_ReportsEveryOccurrence() => Assert.Equal(2, Checker.Check("xyzzy and xyzzy", 0).Count(m => m.Word == "xyzzy"));

    [Fact]
    public void Check_FarWordsGetNoSuggestions() => Assert.Empty(Checker.Check("xyzzyplugh", 3)[0].Suggestions);

    [Fact]
    public void Check_HandlesWindowsLineEndings() => Assert.Equal(2, Checker.Check("the\r\nzzz", 0)[0].Line);

    [Fact]
    public void Dictionary_IsDeduplicatedAndIgnoresBlanks() =>
        Assert.Equal(2, new SpellChecker(["A", "a", " ", "", "b"]).DictionarySize);

    [Fact]
    public void RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => new SpellChecker(null!));
        Assert.Throws<ArgumentNullException>(() => Checker.Check(null!, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Checker.Check("a", -1));
    }
}
