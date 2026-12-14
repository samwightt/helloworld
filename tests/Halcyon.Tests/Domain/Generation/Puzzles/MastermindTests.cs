using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class MastermindTests
{
    [Theory]
    [InlineData("ABCD", "ABCD", 4, 0)]
    [InlineData("ABCD", "DCBA", 0, 4)]
    [InlineData("ABCD", "AABB", 1, 1)]
    [InlineData("AABB", "ABAB", 2, 2)]
    [InlineData("AAAB", "BBBA", 0, 2)]
    [InlineData("ABCD", "EEEE", 0, 0)]
    public void ScoringCountsExactAndMisplacedPegsOnce(string secret, string guess, int exact, int misplaced) =>
        Assert.Equal((exact, misplaced), Mastermind.Score(secret, guess));

    [Fact]
    public void ScoringRefusesDifferentLengths() => Assert.Throws<ArgumentException>(() => Mastermind.Score("AB", "ABC"));

    [Theory]
    [InlineData(2, 2, 4)]
    [InlineData(3, 3, 27)]
    [InlineData(6, 4, 1296)]
    public void AllCodesCoversTheSpace(int colors, int length, int count)
    {
        var codes = Mastermind.AllCodes(colors, length);

        Assert.Equal(count, codes.Count);
        Assert.Equal(count, codes.Distinct().Count());
        Assert.Equal(new string('A', length), codes[0]);
    }

    [Theory]
    [InlineData("abcd", 6, 4, "ABCD")]
    [InlineData("abcg", 6, 4, null)]
    [InlineData("abc", 6, 4, null)]
    [InlineData("ABCD", 3, 4, null)]
    public void NormalizeChecksTheShape(string code, int colors, int length, string? expected) =>
        Assert.Equal(expected, Mastermind.Normalize(code, colors, length));

    [Fact]
    public void RandomCodesAreRepeatableAndFit()
    {
        var code = Mastermind.Random(4, 4, new Random(9));
        Assert.Equal(code, Mastermind.Random(4, 4, new Random(9)));
        Assert.NotNull(Mastermind.Normalize(code, 4, 4));
    }

    [Fact]
    public void EverySmallSecretIsFound()
    {
        foreach (var secret in Mastermind.AllCodes(3, 3))
        {
            var turns = Mastermind.Solve(secret, 3, 3);

            Assert.Equal(secret, turns[^1].Guess);
            Assert.Equal(3, turns[^1].Exact);
            Assert.True(turns.Count <= 5, $"{secret} took {turns.Count}");
        }
    }

    [Fact]
    public void TheClassicGameOpensWithAABBAndFinishesInFiveGuessesOrFewer()
    {
        var turns = Mastermind.Solve("FEDC", 6, 4);

        Assert.Equal("AABB", turns[0].Guess);
        Assert.True(turns.Count <= 5);
        Assert.Equal("FEDC", turns[^1].Guess);
    }

    [Fact]
    public void TheLastTurnAlwaysScoresEveryPegExact() => Assert.All(Mastermind.AllCodes(2, 2), secret => Assert.Equal(2, Mastermind.Solve(secret, 2, 2)[^1].Exact));

    [Fact]
    public void SolveRefusesASecretOfTheWrongShape() => Assert.Throws<ArgumentException>(() => Mastermind.Solve("ABCZ", 4, 4));

    [Theory]
    [InlineData(1, 4)]
    [InlineData(7, 4)]
    [InlineData(4, 1)]
    [InlineData(4, 5)]
    public void ShapesOutOfRangeAreRefused(int colors, int length) => Assert.Throws<ArgumentOutOfRangeException>(() => Mastermind.AllCodes(colors, length));
}
