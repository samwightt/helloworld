using Halcyon.Domain.Text.Readability;

namespace Halcyon.Tests.Domain.Text.Readability;

public class SyllableCounterTests
{
    [Theory]
    [InlineData("cat", 1)]
    [InlineData("the", 1)]
    [InlineData("a", 1)]
    [InlineData("make", 1)]
    [InlineData("tree", 1)]
    [InlineData("table", 2)]
    [InlineData("happy", 2)]
    [InlineData("banana", 3)]
    [InlineData("comprehension", 4)]
    [InlineData("Unquestionably", 5)]
    [InlineData("don't", 1)]
    [InlineData("beautiful", 3)]
    public void WordsGetTheirSyllables(string word, int expected) => Assert.Equal(expected, SyllableCounter.Count(word));

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("'-")]
    public void WordsWithoutLettersHaveNone(string word) => Assert.Equal(0, SyllableCounter.Count(word));
}
