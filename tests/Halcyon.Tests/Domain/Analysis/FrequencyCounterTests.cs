using Halcyon.Domain.Analysis;

namespace Halcyon.Tests.Domain.Analysis;

public class FrequencyCounterTests
{
    private static IEnumerable<string> Counted(string text, FrequencyUnit unit, bool ignoreCase = false) =>
        FrequencyCounter.Count(text, unit, ignoreCase).Select(entry => $"{entry.Item} {entry.Count}");

    [Fact]
    public void ItCountsWordsMostFrequentFirstThenAlphabetically() =>
        Assert.Equal(["the 3", "cat 1", "sat 1"], Counted("the cat sat the the", FrequencyUnit.Words));

    [Fact]
    public void WordsAreCaseSensitiveUnlessAsked()
    {
        Assert.Equal(["The 1", "the 1"], Counted("the The", FrequencyUnit.Words));
        Assert.Equal(["the 2"], Counted("the The", FrequencyUnit.Words, true));
    }

    [Fact]
    public void LettersSkipEverythingElse() => Assert.Equal(["a 2", "b 1"], Counted("a, b! 12 a.", FrequencyUnit.Letters));

    [Fact]
    public void CharactersKeepPunctuationAndDigitsButNotWhitespace() =>
        Assert.Equal(["! 2", "1 1"], Counted("!1 !\n", FrequencyUnit.Characters));

    [Fact]
    public void LinesAreCountedWholeAndBlanksSkipped() =>
        Assert.Equal(["b c 2", "a 1"], Counted("b c\n\na\nb c\n   \n", FrequencyUnit.Lines));

    [Fact]
    public void PairsStayInsideWords() => Assert.Equal(["ab 2", "bc 1", "ca 1"], Counted("abc ab ca", FrequencyUnit.Pairs));

    [Fact]
    public void AccentedLettersCountAsOneLetter() => Assert.Equal(["é 2"], Counted("é é", FrequencyUnit.Letters));

    [Fact]
    public void EmptyTextGivesNothing()
    {
        foreach (var unit in Enum.GetValues<FrequencyUnit>())
        {
            Assert.Empty(FrequencyCounter.Count(string.Empty, unit, false));
        }
    }

    [Fact]
    public void NullIsRejected() => Assert.Throws<ArgumentNullException>(() => FrequencyCounter.Count(null!, FrequencyUnit.Words, false));
}
