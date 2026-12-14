using Halcyon.Domain.Text.Wordle;

namespace Halcyon.Tests.Domain.Text.Wordle;

public class WordleTests
{
    [Theory]
    [InlineData("crane", "crane", "ggggg")]
    [InlineData("crane", "slate", "bbgbg")]
    [InlineData("speed", "abide", "bbyby")]
    [InlineData("allee", "eagle", "yybyg")]
    [InlineData("aaaaa", "banal", "bgbgb")]
    [InlineData("CRANE", "crane", "ggggg")]
    public void Score_MarksRightPlaceElsewhereAndAbsent(string guess, string answer, string expected) =>
        Assert.Equal(expected, WordleFeedback.Score(guess, answer));

    [Fact]
    public void Score_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => WordleFeedback.Score(null!, "a"));
        Assert.Throws<ArgumentNullException>(() => WordleFeedback.Score("a", null!));
        Assert.Throws<ArgumentException>(() => WordleFeedback.Score("ab", "abc"));
    }

    [Fact]
    public void Candidates_KeepWordsThatWouldGiveTheSameFeedback()
    {
        string[] words = ["slate", "crane", "stale", "steal", "least"];

        Assert.Equal(["slate", "stale"], WordleSolver.Candidates(words, [("crane", "bbgbg")]));
    }

    [Fact]
    public void Candidates_CombineSeveralClues()
    {
        string[] words = ["slate", "crane", "stale", "steal", "least"];

        Assert.Equal(["stale"], WordleSolver.Candidates(words, [("crane", "bbgbg"), ("slate", "gygyg")]));
    }

    [Fact]
    public void Candidates_IgnoreCaseDuplicatesAndWordsOfOtherLengths() =>
        Assert.Equal(["crane"], WordleSolver.Candidates(["CRANE", "crane", "cran"], [("crane", "ggggg")]));

    [Fact]
    public void Candidates_WithNoCluesAreEveryWord() => Assert.Equal(["a", "b"], WordleSolver.Candidates(["a", "b"], []));

    [Fact]
    public void Suggest_PicksTheMostInformativeCandidate() =>
        Assert.Equal("cat", WordleSolver.Suggest(["cat", "sat", "mat", "sit"]));

    [Fact]
    public void Suggest_OfNothingIsNull() => Assert.Null(WordleSolver.Suggest([]));

    [Fact]
    public void Suggest_OfOneWordIsThatWord() => Assert.Equal("only", WordleSolver.Suggest(["only"]));

    [Fact]
    public void Solver_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => WordleSolver.Candidates(null!, []));
        Assert.Throws<ArgumentNullException>(() => WordleSolver.Candidates([], null!));
        Assert.Throws<ArgumentNullException>(() => WordleSolver.Suggest(null!));
    }
}
