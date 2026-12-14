using Halcyon.Domain.Text.Poetry;

namespace Halcyon.Tests.Domain.Text.Poetry;

public class HaikuMakerTests
{
    private const string Vocabulary = "the quiet moon rises over silent water while old cherry blossoms fall and gently drift";

    private static int Syllables(string line) => line.Split(' ').Sum(SyllableCounter.Count);

    [Fact]
    public void EveryLineScansExactly()
    {
        var poems = HaikuMaker.Make(Vocabulary, 25, new Random(1));

        Assert.Equal(25, poems.Count);
        Assert.All(poems, poem =>
        {
            Assert.Equal([5, 7, 5], poem.Select(Syllables));
        });
    }

    [Fact]
    public void OnlyWordsFromTheTextAreUsed()
    {
        var allowed = Vocabulary.Split(' ').ToHashSet();

        var words = HaikuMaker.Make(Vocabulary, 10, new Random(2)).SelectMany(poem => poem).SelectMany(line => line.Split(' '));

        Assert.All(words, word => Assert.Contains(word, allowed));
    }

    [Fact]
    public void TheSameSeedGivesTheSamePoems() =>
        Assert.Equal(
            HaikuMaker.Make(Vocabulary, 3, new Random(5)).Select(poem => string.Join('/', poem)),
            HaikuMaker.Make(Vocabulary, 3, new Random(5)).Select(poem => string.Join('/', poem)));

    [Fact]
    public void DifferentSeedsGiveDifferentPoems() =>
        Assert.NotEqual(
            HaikuMaker.Make(Vocabulary, 3, new Random(5)).Select(poem => string.Join('/', poem)),
            HaikuMaker.Make(Vocabulary, 3, new Random(6)).Select(poem => string.Join('/', poem)));

    [Fact]
    public void DigitsAndMixedTokensAreNotVocabulary()
    {
        var words = HaikuMaker.Make("one 2 three4 ten six eleven cat", 5, new Random(3)).SelectMany(poem => poem).SelectMany(line => line.Split(' '));

        Assert.DoesNotContain(words, word => word.Any(char.IsDigit));
    }

    [Fact]
    public void ALonelySingleSyllableWordCanStillMakeEveryLine() =>
        Assert.All(HaikuMaker.Make("go", 1, new Random(1))[0], line => Assert.All(line.Split(' '), word => Assert.Equal("go", word)));

    [Fact]
    public void WordsThatCannotAddUpToFiveAreRejected() =>
        Assert.Throws<InvalidOperationException>(() => HaikuMaker.Make("international extraordinary", 1, new Random(1)));

    [Fact]
    public void AnEmptyTextIsRejected() => Assert.Throws<InvalidOperationException>(() => HaikuMaker.Make("", 1, new Random(1)));

    [Fact]
    public void BadArgumentsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => HaikuMaker.Make("go", 0, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => HaikuMaker.Make(null!, 1, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => HaikuMaker.Make("go", 1, null!));
    }
}
