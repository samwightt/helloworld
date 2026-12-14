using Halcyon.Domain.Analysis;

namespace Halcyon.Tests.Domain.Analysis;

public class TextStatisticsTests
{
    [Fact]
    public void ItCountsLinesWordsSentencesAndCharacters()
    {
        var statistics = TextStatistics.Of("Hello there. How are you?\nFine!\n");

        Assert.Equal(2, statistics.Lines);
        Assert.Equal(6, statistics.Words);
        Assert.Equal(3, statistics.Sentences);
        Assert.Equal(32, statistics.Characters);
    }

    [Fact]
    public void EmptyText_HasNothing()
    {
        var statistics = TextStatistics.Of("");

        Assert.Equal(0, statistics.Lines);
        Assert.Equal(0, statistics.Words);
        Assert.Equal(0, statistics.Sentences);
        Assert.Equal(0, statistics.UniqueWords);
        Assert.Equal(0, statistics.AverageWordLength);
        Assert.Equal("", statistics.LongestWord);
        Assert.Equal(0, statistics.ReadingMinutes);
        Assert.Empty(statistics.TopWords(5));
    }

    [Fact]
    public void WhitespaceOnly_HasNoSentences() =>
        Assert.Equal(0, TextStatistics.Of("   \n  ").Sentences);

    [Fact]
    public void ATextWithoutAClosingMark_StillCountsItsLastSentence() =>
        Assert.Equal(2, TextStatistics.Of("One. Two").Sentences);

    [Fact]
    public void AnEllipsisOrRepeatedMarks_AreOneSentenceEnd() =>
        Assert.Equal(2, TextStatistics.Of("Wait... what?! Yes.").Sentences - 1);

    [Fact]
    public void WindowsLineEndings_CountOncePerLine() =>
        Assert.Equal(2, TextStatistics.Of("a\r\nb\r\n").Lines);

    [Fact]
    public void Words_KeepInnerApostrophesAndHyphensAndNonAsciiLetters()
    {
        var statistics = TextStatistics.Of("Don't stop well-known café — 42");

        Assert.Equal(5, statistics.Words);
        Assert.Equal("well-known", statistics.LongestWord);
    }

    [Fact]
    public void UniqueWords_IgnoreCase() =>
        Assert.Equal(2, TextStatistics.Of("The the THE cat").UniqueWords);

    [Fact]
    public void Average_AndLongest_AreMeasuredOverWords()
    {
        var statistics = TextStatistics.Of("aa bbbb cccc");

        Assert.Equal(10d / 3, statistics.AverageWordLength, 5);
        Assert.Equal("bbbb", statistics.LongestWord);
    }

    [Fact]
    public void ReadingTime_IsWordsOverTheReadingSpeed() =>
        Assert.Equal(1.0, TextStatistics.Of(string.Join(' ', Enumerable.Repeat("word", TextStatistics.WordsPerMinute))).ReadingMinutes);

    [Fact]
    public void TopWords_AreMostUsedFirstWithTiesAlphabetical()
    {
        var top = TextStatistics.Of("b a B c a b d").TopWords(3);

        Assert.Equal([("b", 3), ("a", 2), ("c", 1)], top);
    }

    [Fact]
    public void TopWords_CanSkipShortWordsAndAskForNone()
    {
        var statistics = TextStatistics.Of("a a a bb bb ccc");

        Assert.Equal([("bb", 2), ("ccc", 1)], statistics.TopWords(5, 2));
        Assert.Empty(statistics.TopWords(0));
    }

    [Fact]
    public void BadArguments_AreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => TextStatistics.Of(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStatistics.Of("a").TopWords(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStatistics.Of("a").TopWords(1, 0));
    }
}
