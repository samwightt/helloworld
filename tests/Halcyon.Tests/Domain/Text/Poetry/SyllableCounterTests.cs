using Halcyon.Domain.Text.Poetry;

namespace Halcyon.Tests.Domain.Text.Poetry;

public class SyllableCounterTests
{
    [Theory]
    [InlineData("cat", 1)]
    [InlineData("the", 1)]
    [InlineData("water", 2)]
    [InlineData("banana", 3)]
    [InlineData("beautiful", 3)]
    [InlineData("table", 2)]
    [InlineData("make", 1)]
    [InlineData("jumped", 1)]
    [InlineData("wanted", 2)]
    [InlineData("simple", 2)]
    [InlineData("rhythm", 1)]
    [InlineData("A", 1)]
    [InlineData("be", 1)]
    [InlineData("library", 3)]
    public void ItEstimatesCommonWords(string word, int expected) => Assert.Equal(expected, SyllableCounter.Count(word));

    [Fact]
    public void CaseAndPunctuationAreIgnored() => Assert.Equal(SyllableCounter.Count("water"), SyllableCounter.Count("WA-ter!"));

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("'-'")]
    public void WordsWithoutLettersHaveNone(string word) => Assert.Equal(0, SyllableCounter.Count(word));

    [Fact]
    public void NullIsRejected() => Assert.Throws<ArgumentNullException>(() => SyllableCounter.Count(null!));
}
