using Halcyon.Domain.Text.Anagrams;

namespace Halcyon.Tests.Domain.Text.Anagrams;

public class AnagramFinderTests
{
    private const string Words = "listen silent enlist tinsel inlets stone notes onset cat act tac dog god sun";

    private static IEnumerable<string> Groups(string text, int minLength = 1) =>
        AnagramFinder.Groups(text, minLength).Select(group => string.Join(' ', group));

    [Fact]
    public void ItGroupsAnagramsBiggestFirst() =>
        Assert.Equal(["enlist inlets listen silent tinsel", "act cat tac", "notes onset stone", "dog god"], Groups(Words));

    [Fact]
    public void WordsWithoutPartnersAreLeftOut() => Assert.DoesNotContain("sun", string.Join(' ', Groups(Words)));

    [Fact]
    public void CaseAndRepeatsDoNotMatter() => Assert.Equal(["act cat"], Groups("Cat ACT cat Act"));

    [Fact]
    public void ADifferentSpellingOfTheSameWordIsNotItsOwnAnagram() => Assert.Empty(Groups("Dog dog DOG"));

    [Fact]
    public void ShortWordsCanBeIgnored() => Assert.Equal(["dog god"], Groups("a a dog god no on", 3));

    [Fact]
    public void ApostrophesAndDigitsAreIgnoredWhenComparing() => Assert.Equal(["don't dont"], Groups("dont don't"));

    [Fact]
    public void ExactMatchesUseEveryLetterOnce() =>
        Assert.Equal(["enlist", "inlets", "listen", "silent", "tinsel"], AnagramFinder.Matching(Words, "Listen", false, 1));

    [Fact]
    public void ExactMatchesExcludeShorterAndLongerWords() => Assert.Empty(AnagramFinder.Matching("lis listens", "listen", false, 1));

    [Fact]
    public void PartialMatchesAreLongestFirstThenAlphabetical() =>
        Assert.Equal(["listen", "silent", "tins", "lit", "sit"], AnagramFinder.Matching("sit lit listen tins silent zebra ", "listen", true, 1).Take(5));

    [Fact]
    public void PartialMatchesRespectLetterCounts() =>
        Assert.Equal(["tot"], AnagramFinder.Matching("tot toot", "tot", true, 1));

    [Fact]
    public void PartialMatchesCanSkipShortWords() => Assert.Equal(["silent"], AnagramFinder.Matching("it silent", "listen", true, 3));

    [Fact]
    public void MinLengthBelowOneIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AnagramFinder.Groups("a", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => AnagramFinder.Matching("a", "a", false, 0));
    }

    [Fact]
    public void NullsAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => AnagramFinder.Groups(null!, 1));
        Assert.Throws<ArgumentNullException>(() => AnagramFinder.Matching("a", null!, false, 1));
    }
}
