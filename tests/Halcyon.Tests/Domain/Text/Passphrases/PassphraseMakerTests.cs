using Halcyon.Domain.Text.Passphrases;

namespace Halcyon.Tests.Domain.Text.Passphrases;

public class PassphraseMakerTests
{
    private const string Text = "Zebra apple mango, apple 42 x1 cat it";

    private static int First(int bound) => 0;

    private static int Last(int bound) => bound - 1;

    private static PassphraseMaker Maker(int min = 3, int max = 12) => PassphraseMaker.From(Text, min, max);

    [Fact]
    public void TheVocabularyIsSortedDistinctLowerCaseLetterWordsInRange() => Assert.Equal(4, Maker().VocabularySize);

    [Fact]
    public void ItJoinsWordsWithTheSeparator() => Assert.Equal("apple-apple-apple", Maker().Make(3, "-", false, false, First));

    [Fact]
    public void ItPicksFromTheWholeVocabulary() => Assert.Equal("zebra.zebra", Maker().Make(2, ".", false, false, Last));

    [Fact]
    public void ItCanCapitalize() => Assert.Equal("Apple Apple", Maker().Make(2, " ", true, false, First));

    [Fact]
    public void ItCanAppendADigit() => Assert.Equal("apple0", Maker().Make(1, "", false, true, First));

    [Fact]
    public void ADigitIsPickedFromZeroToNine() => Assert.EndsWith("9", Maker().Make(1, "-", false, true, Last));

    [Fact]
    public void LengthLimitsChooseTheVocabulary()
    {
        Assert.Equal(2, Maker(2, 3).VocabularySize);
        Assert.Equal(3, Maker(5, 5).VocabularySize);
    }

    [Fact]
    public void EntropyIsLogTwoOfTheNumberOfChoices()
    {
        var maker = Maker();

        Assert.Equal(8, maker.Entropy(4, false), 10);
        Assert.Equal(8 + Math.Log2(10), maker.Entropy(4, true), 10);
    }

    [Fact]
    public void ARealRandomSourceGivesVariety()
    {
        var random = new Random(1);

        var phrases = Enumerable.Range(0, 20).Select(_ => Maker().Make(3, "-", false, false, random.Next)).Distinct().Count();

        Assert.True(phrases > 5);
    }

    [Fact]
    public void TooFewWordsAreRejected()
    {
        Assert.Throws<InvalidOperationException>(() => PassphraseMaker.From("only", 1, 12));
        Assert.Throws<InvalidOperationException>(() => PassphraseMaker.From("", 1, 12));
        Assert.Throws<InvalidOperationException>(() => PassphraseMaker.From(Text, 20, 30));
    }

    [Fact]
    public void BadArgumentsAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => PassphraseMaker.From(null!, 1, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => PassphraseMaker.From(Text, 0, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => PassphraseMaker.From(Text, 5, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => Maker().Make(0, "-", false, false, First));
        Assert.Throws<ArgumentNullException>(() => Maker().Make(1, null!, false, false, First));
        Assert.Throws<ArgumentNullException>(() => Maker().Make(1, "-", false, false, null!));
    }
}
