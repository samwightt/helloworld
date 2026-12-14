using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Tests.Domain.Text.Tokenizing;

public class WordTokenizerTests
{
    [Fact]
    public void ItSplitsOnPunctuationAndSpace() => Assert.Equal(["Hello", "world", "42"], WordTokenizer.Words("Hello, world! 42."));

    [Fact]
    public void InnerApostrophesAndHyphensStayInTheWord() => Assert.Equal(["don't", "well-known", "it’s"], WordTokenizer.Words("don't well-known it’s"));

    [Fact]
    public void LoneHyphensAndQuotesAreNotWords() => Assert.Equal(["a", "b"], WordTokenizer.Words("a - ' b -"));

    [Fact]
    public void AccentedLettersAreWordLetters() => Assert.Equal(["café", "naïve"], WordTokenizer.Words("café, naïve"));

    [Fact]
    public void NoWordsGivesNothing() => Assert.Empty(WordTokenizer.Words(" ... "));

    [Fact]
    public void NullIsRejected() => Assert.Throws<ArgumentNullException>(() => WordTokenizer.Words(null!));
}
