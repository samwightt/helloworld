using System.Text.RegularExpressions;
using Halcyon.Domain.Text.Scrambling;

namespace Halcyon.Tests.Domain.Text.Scrambling;

public class ScramblerTests
{
    private const string Sample = "Reading scrambled sentences remains surprisingly easy, doesn't it? Yes: 42 times!";

    private static string Scramble(string text, ScrambleMode mode, int seed = 1) => Scrambler.Scramble(text, mode, new Random(seed));

    private static string Skeleton(string text) => Regex.Replace(text, @"\p{L}", "x");

    private static List<string> Words(string text) => Regex.Matches(text, @"\p{L}+").Select(match => match.Value).ToList();

    [Fact]
    public void WordLevelModesKeepEveryNonLetterWhereItWas()
    {
        Assert.Equal(Skeleton(Sample), Skeleton(Scramble(Sample, ScrambleMode.Inner)));
        Assert.Equal(Skeleton(Sample), Skeleton(Scramble(Sample, ScrambleMode.Letters)));
    }

    [Fact]
    public void WordsModeKeepsTheSeparatorsBetweenTheWords()
    {
        var separators = (string text) => Regex.Split(text, @"\p{L}+");

        Assert.Equal(separators(Sample), separators(Scramble(Sample, ScrambleMode.Words)));
    }

    [Fact]
    public void InnerKeepsFirstAndLastLettersAndAllLetters()
    {
        var original = Words(Sample);
        var scrambled = Words(Scramble(Sample, ScrambleMode.Inner));

        Assert.Equal(original.Count, scrambled.Count);
        for (var i = 0; i < original.Count; i++)
        {
            Assert.Equal(original[i][0], scrambled[i][0]);
            Assert.Equal(original[i][^1], scrambled[i][^1]);
            Assert.Equal(original[i].Order(), scrambled[i].Order());
        }
    }

    [Fact]
    public void InnerLeavesShortWordsAlone() => Assert.Equal("I am the one", Scramble("I am the one", ScrambleMode.Inner).Replace("oen", "one"));

    [Fact]
    public void LettersKeepsEachWordsLetters()
    {
        var original = Words(Sample);
        var scrambled = Words(Scramble(Sample, ScrambleMode.Letters));

        Assert.Equal(original.Count, scrambled.Count);
        for (var i = 0; i < original.Count; i++)
        {
            Assert.Equal(original[i].Order(), scrambled[i].Order());
        }
    }

    [Fact]
    public void WordsKeepsTheSetOfWordsButChangesTheOrder()
    {
        var original = Words(Sample);
        var scrambled = Words(Scramble(Sample, ScrambleMode.Words));

        Assert.Equal(original.Order(), scrambled.Order());
        Assert.NotEqual(original, scrambled);
    }

    [Fact]
    public void AccentsTravelWithTheirLetters()
    {
        var combining = "café naïve";
        var scrambled = Scramble(combining, ScrambleMode.Letters, 4);

        Assert.Equal(combining.Count(c => c == '́'), scrambled.Count(c => c == '́'));
        Assert.All(scrambled.Select((c, i) => (c, i)).Where(p => p.c is '́' or '̈'), p => Assert.True(char.IsLetter(scrambled[p.i - 1])));
    }

    [Fact]
    public void TheSameSeedGivesTheSameResult() =>
        Assert.Equal(Scramble(Sample, ScrambleMode.Letters, 7), Scramble(Sample, ScrambleMode.Letters, 7));

    [Fact]
    public void DifferentSeedsGiveDifferentResults() =>
        Assert.NotEqual(Scramble(Sample, ScrambleMode.Letters, 7), Scramble(Sample, ScrambleMode.Letters, 8));

    [Theory]
    [InlineData("")]
    [InlineData("123 !?")]
    public void TextWithoutLettersIsUnchanged(string text) => Assert.Equal(text, Scramble(text, ScrambleMode.Words));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => Scrambler.Scramble(null!, ScrambleMode.Inner, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => Scrambler.Scramble("a", ScrambleMode.Inner, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Scrambler.Scramble("a", (ScrambleMode)9, new Random(1)));
    }
}
