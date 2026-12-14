using Halcyon.Domain.Text.Readability;

namespace Halcyon.Tests.Domain.Text.Readability;

public class ReadabilityReportTests
{
    [Fact]
    public void ItCountsWordsSentencesAndSyllables()
    {
        var report = ReadabilityReport.Measure("The cat sat. Did it? Yes!");

        Assert.Equal(6, report.Words);
        Assert.Equal(3, report.Sentences);
        Assert.Equal(6, report.Syllables);
        Assert.Equal(17, report.Letters);
    }

    [Fact]
    public void TextWithoutAFinalStopCountsItsLastSentence() =>
        Assert.Equal(2, ReadabilityReport.Measure("One thing. Another thing").Sentences);

    [Fact]
    public void ContractionsAndHyphensStayOneWord() =>
        Assert.Equal(4, ReadabilityReport.Measure("Don't use well-known words.").Words);

    [Fact]
    public void DecimalPointsDoNotEndASentence() => Assert.Equal(1, ReadabilityReport.Measure("It cost 3.50 dollars.").Sentences);

    [Fact]
    public void AnEllipsisEndsOneSentence() => Assert.Equal(2, ReadabilityReport.Measure("Wait... what?").Sentences);

    [Fact]
    public void TheScoresFollowTheFormulas()
    {
        // 6 words, 1 sentence, 6 syllables, 17 letters.
        var report = ReadabilityReport.Measure("The cat sat on the mat.");

        Assert.Equal(206.835 - (1.015 * 6) - (84.6 * 6 / 6), report.ReadingEase, 6);
        Assert.Equal((0.39 * 6) + (11.8 * 6 / 6) - 15.59, report.GradeLevel, 6);
    }

    [Fact]
    public void LongWordsAreHarderToRead()
    {
        var simple = ReadabilityReport.Measure("The cat sat on the mat.");
        var hard = ReadabilityReport.Measure("Unquestionably, comprehension necessitates sophisticated vocabulary.");

        Assert.True(hard.ReadingEase < simple.ReadingEase);
        Assert.True(hard.GradeLevel > simple.GradeLevel);
        Assert.True(hard.ColemanLiau > simple.ColemanLiau);
        Assert.True(hard.AutomatedReadability > simple.AutomatedReadability);
    }

    [Theory]
    [InlineData("The cat sat on the mat.", "very easy")]
    [InlineData("Unquestionably, comprehension necessitates sophisticated vocabulary.", "very difficult")]
    public void TheVerdictNamesTheDifficulty(string text, string expected) => Assert.Equal(expected, ReadabilityReport.Measure(text).Verdict);

    [Theory]
    [InlineData("")]
    [InlineData("123 ... !!!")]
    public void TextWithoutWordsIsRejected(string text) => Assert.Throws<ArgumentException>(() => ReadabilityReport.Measure(text));
}
