using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Observation;

public class RunPhasesTests
{
    [Fact]
    public void Follows_IsTrueForEachNextStage()
    {
        Assert.True(RunPhase.Announcing.Follows(RunPhase.Pending));
        Assert.True(RunPhase.Performing.Follows(RunPhase.Announcing));
        Assert.True(RunPhase.Concluding.Follows(RunPhase.Performing));
    }

    [Fact]
    public void Follows_IsFalseForSkippedRepeatedOrEarlierStages()
    {
        Assert.False(RunPhase.Performing.Follows(RunPhase.Pending));
        Assert.False(RunPhase.Concluding.Follows(RunPhase.Announcing));
        Assert.False(RunPhase.Announcing.Follows(RunPhase.Announcing));
        Assert.False(RunPhase.Announcing.Follows(RunPhase.Concluding));
        Assert.False(RunPhase.Pending.Follows(RunPhase.Concluding));
    }
}
