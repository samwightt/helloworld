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
}
