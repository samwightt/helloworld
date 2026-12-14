using Halcyon.Domain.Text.Ladders;

namespace Halcyon.Tests.Domain.Text.Ladders;

public class WordLadderTests
{
    private static readonly string[] Words = ["hit", "hot", "dot", "dog", "cog", "lot", "log", "cot"];

    [Fact]
    public void Find_ReturnsAShortestLadder()
    {
        var ladder = WordLadder.Find(Words, "hit", "cog")!;

        Assert.Equal(4, ladder.Count);
        Assert.Equal("hit", ladder[0]);
        Assert.Equal("cog", ladder[^1]);
        for (var index = 1; index < ladder.Count; index++)
        {
            Assert.Equal(1, ladder[index].Zip(ladder[index - 1]).Count(pair => pair.First != pair.Second));
        }
    }

    [Fact]
    public void Find_FindsTheShortestEvenWhenLongerRoutesExist() =>
        Assert.Equal(["hit", "hot", "cot", "cog"], WordLadder.Find(Words, "hit", "cog"));

    [Fact]
    public void Find_ReturnsNullWhenNoLadderExists() => Assert.Null(WordLadder.Find(["hot", "dog"], "hit", "cog"));

    [Fact]
    public void Find_OfTheSameWordIsJustThatWord() => Assert.Equal(["cat"], WordLadder.Find([], "cat", "CAT"));

    [Fact]
    public void Find_AddsTheEndpointsEvenWhenTheyAreNotListed() =>
        Assert.Equal(["cat", "cot"], WordLadder.Find([], "cat", "cot"));

    [Fact]
    public void Find_IgnoresCaseAndWordsOfOtherLengths() =>
        Assert.Equal(["cat", "cot", "dot"], WordLadder.Find(["COT", "DOT", "cats", "xx"], "Cat", "dot"));

    [Fact]
    public void Find_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => WordLadder.Find(null!, "a", "b"));
        Assert.Throws<ArgumentNullException>(() => WordLadder.Find([], null!, "b"));
        Assert.Throws<ArgumentNullException>(() => WordLadder.Find([], "a", null!));
        Assert.Throws<ArgumentException>(() => WordLadder.Find([], "ab", "abc"));
        Assert.Throws<ArgumentException>(() => WordLadder.Find([], " ", " "));
    }
}
