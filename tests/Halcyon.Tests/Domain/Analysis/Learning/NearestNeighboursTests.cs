using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class NearestNeighboursTests
{
    private const string Data = "0 0 a\n0 1 a\n1 0 a\n1 1 a\n9 9 b\n9 10 b\n10 9 b\n10 10 b\n";

    [Fact]
    public void ItLabelsByTheNearestGroup()
    {
        var model = NearestNeighbours.Parse(Data);

        Assert.Equal("a", model.Classify(2, 2, 3).Label);
        Assert.Equal("b", model.Classify(8, 8, 3).Label);
    }

    [Fact]
    public void TheVoteIsReported()
    {
        var verdict = NearestNeighbours.Parse(Data).Classify(5, 5, 5);

        Assert.Equal(5, verdict.Votes.Sum(v => v.Votes));
        Assert.Equal(verdict.Label, verdict.Votes[0].Label);
    }

    [Fact]
    public void ATieGoesToTheNearerVoters() => Assert.Equal("a", NearestNeighbours.Parse("0 0 a\n10 0 b").Classify(3, 0, 2).Label);

    [Fact]
    public void WellSeparatedGroupsAreAlwaysRight()
    {
        var model = NearestNeighbours.Parse(Data);

        Assert.Equal(1.0, model.LeaveOneOutAccuracy(3));
        Assert.Equal((1, 1.0), model.BestK(5));
    }

    [Fact]
    public void AnOutlierCostsAccuracy()
    {
        var model = NearestNeighbours.Parse(Data + "0.5 0.5 b\n");

        Assert.True(model.LeaveOneOutAccuracy(3) < 1.0);
    }

    [Fact]
    public void CommentsBlankLinesAndCommasAreAccepted() => Assert.Equal(2, NearestNeighbours.Parse("# data\n\n1, 2, a # one\n3, 4, b").Count);

    [Theory]
    [InlineData("1 2")]
    [InlineData("1 x a\n2 3 b")]
    [InlineData("1 2 a")]
    public void BadTrainingDataIsRefused(string text) => Assert.Throws<FormatException>(() => NearestNeighbours.Parse(text));

    [Fact]
    public void BadNeighbourCountsAreRefused()
    {
        var model = NearestNeighbours.Parse(Data);

        Assert.Throws<ArgumentOutOfRangeException>(() => model.Classify(0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Classify(0, 0, 9));
        Assert.Throws<ArgumentOutOfRangeException>(() => model.LeaveOneOutAccuracy(8));
    }
}
