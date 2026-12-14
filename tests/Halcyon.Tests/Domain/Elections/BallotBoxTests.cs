using Halcyon.Domain.Elections;

namespace Halcyon.Tests.Domain.Elections;

public class BallotBoxTests
{
    // The classic example: Memphis is the first choice of many but loses head to head.
    private const string Tennessee =
        "42: Memphis > Nashville > Chattanooga > Knoxville\n"
        + "26: Nashville > Chattanooga > Knoxville > Memphis\n"
        + "15: Chattanooga > Knoxville > Nashville > Memphis\n"
        + "17: Knoxville > Chattanooga > Nashville > Memphis\n";

    private static BallotBox Box(string text = Tennessee) => BallotBox.Parse(text);

    [Fact]
    public void Parse_CountsWeightsAndFindsCandidates()
    {
        var box = Box();

        Assert.Equal(100, box.Count);
        Assert.Equal(["Chattanooga", "Knoxville", "Memphis", "Nashville"], box.Candidates);
    }

    [Fact]
    public void Parse_AcceptsCommasCommentsAndBlankLines() =>
        Assert.Equal(2, Box("# votes\n\nA, B\nB > A\n").Count);

    [Theory]
    [InlineData("")]
    [InlineData("# only a comment")]
    [InlineData("A > B > A")]
    [InlineData(">")]
    [InlineData("0: A > B")]
    public void Parse_RejectsBadBallots(string text) => Assert.Throws<FormatException>(() => BallotBox.Parse(text));

    [Fact]
    public void Parse_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => BallotBox.Parse(null!));

    [Fact]
    public void Plurality_PicksTheMostFirstChoices()
    {
        var result = Box().Plurality();

        Assert.Equal("Memphis", result.Winner);
        Assert.Equal("Memphis: 42 first choices", result.Report[0]);
    }

    [Fact]
    public void Plurality_ReportsATieWithNoWinner()
    {
        var result = Box("A > B\nB > A").Plurality();

        Assert.Null(result.Winner);
        Assert.Contains("tie between A, B", result.Report);
    }

    [Fact]
    public void Borda_ScoresByPosition() => Assert.Equal("Nashville", Box().Borda().Winner);

    [Fact]
    public void Borda_GivesUnrankedCandidatesNothing()
    {
        var result = Box("A > B > C\nC").Borda();

        Assert.Contains("C: 2 points", result.Report);
    }

    [Fact]
    public void InstantRunoff_TransfersVotesUntilAMajority()
    {
        var result = Box().InstantRunoff();

        Assert.Equal("Knoxville", result.Winner);
        Assert.Equal("round 1: Memphis 42, Nashville 26, Knoxville 17, Chattanooga 15", result.Report[0]);
        Assert.Equal("Chattanooga is eliminated", result.Report[1]);
        Assert.Contains("Knoxville wins with 58 of 100 ballots in play", result.Report);
    }

    [Fact]
    public void InstantRunoff_WinsOutrightOnAFirstRoundMajority()
    {
        var result = Box("3: A > B\nB > A").InstantRunoff();

        Assert.Equal("A", result.Winner);
        Assert.Equal(2, result.Report.Count);
    }

    [Fact]
    public void InstantRunoff_ReportsAFullTie()
    {
        var result = Box("A > B\nB > A").InstantRunoff();

        Assert.Null(result.Winner);
        Assert.Contains("tie between A, B", result.Report);
    }

    [Fact]
    public void InstantRunoff_SkipsExhaustedBallots()
    {
        var result = Box("2: A\n2: B > A\n3: C > B").InstantRunoff();

        Assert.NotNull(result.Winner);
    }

    [Fact]
    public void Condorcet_FindsTheCandidateWhoBeatsEveryone()
    {
        var result = Box().Condorcet();

        Assert.Equal("Nashville", result.Winner);
        Assert.Contains("Memphis vs Nashville: 42-58 (Nashville wins)", result.Report);
        Assert.Equal("Nashville beats every other candidate", result.Report[^1]);
    }

    [Fact]
    public void Condorcet_ReportsACycleWithNoWinner()
    {
        var result = Box("A > B > C\nB > C > A\nC > A > B").Condorcet();

        Assert.Null(result.Winner);
        Assert.Equal("no Condorcet winner", result.Report[^1]);
    }

    [Fact]
    public void Condorcet_CountsTiesAsNoWinForEitherSide() =>
        Assert.Contains("A vs B: 1-1 (tie)", Box("A > B\nB > A").Condorcet().Report);
}
