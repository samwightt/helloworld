using Halcyon.Domain.Patterns.Sequencing;

namespace Halcyon.Tests.Domain.Patterns.Sequencing;

public class BroadcastFailureTests
{
    [Fact]
    public void Of_ReadsAsOneClausePerFailingMember()
    {
        var failure = BroadcastFailure.Of(3, [(1, "A", new InvalidOperationException("one.")), (3, "C", new ArgumentException("three"))]);

        Assert.StartsWith("2 of 3 elements failed: #1 A: one. #3 C: three.", failure.Message);
        Assert.Equal([1, 3], failure.Positions);
        Assert.Equal(3, failure.Members);
        Assert.Equal(2, failure.InnerExceptions.Count);
    }

    [Fact]
    public void Of_RefusesNoFailuresOrMoreFailuresThanMembers()
    {
        Assert.Throws<ArgumentException>(() => BroadcastFailure.Of(2, []));
        Assert.Throws<ArgumentException>(() =>
            BroadcastFailure.Of(1, [(1, "A", new Exception()), (1, "A", new Exception())]));
        Assert.Throws<ArgumentNullException>(() => BroadcastFailure.Of(1, null!));
    }

    private static (int, string, Exception) Failed(int position, string message) =>
        (position, "M", new InvalidOperationException(message));

    [Fact]
    public void Of_PutsEachReasonOnOneLine()
    {
        var failure = BroadcastFailure.Of(2, [Failed(1, "first\r\n  line"), Failed(2, "x")]);

        Assert.StartsWith("2 of 2 elements failed: #1 M: first line. #2 M: x.", failure.Message);
    }

    [Fact]
    public void Of_CutsALongReasonAndMarksIt()
    {
        var failure = BroadcastFailure.Of(2, [Failed(1, new string('w', 300)), Failed(2, "x")]);

        var clause = failure.Message.Split(" #2")[0];
        Assert.EndsWith("…", clause);
        Assert.True(clause.Length < 150);
    }

    [Fact]
    public void Of_NamesTheExceptionWhenItsMessageIsBlank()
    {
        var failure = BroadcastFailure.Of(2, [Failed(1, "  "), Failed(2, "x")]);

        Assert.Contains("#1 M: InvalidOperationException.", failure.Message);
    }

    [Fact]
    public void Of_SummarisesFailuresPastTheLimit()
    {
        var failed = Enumerable.Range(1, 9).Select(i => Failed(i, $"f{i}")).ToList();

        var failure = BroadcastFailure.Of(9, failed);

        Assert.Contains("#6 M: f6.", failure.Message);
        Assert.DoesNotContain("#7 M", failure.Message);
        Assert.Contains("and 3 more.", failure.Message);
        Assert.Equal(9, failure.Positions.Count);
        Assert.Equal(9, failure.InnerExceptions.Count);
    }

    [Fact]
    public void Of_NamesTheBroadcastWhoseFailuresAreMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => BroadcastFailure.Of(3, null!));
        Assert.Equal("failed", failure.ParamName);
        Assert.Contains("broadcast of 3 members", failure.Message);
    }
}
