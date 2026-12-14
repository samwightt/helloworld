using Halcyon.Composition.Observation.Running;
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

    [Theory]
    [InlineData(0, "enter Announcing")]
    [InlineData(1, "enter Performing")]
    [InlineData(2, "enter Concluding")]
    [InlineData(3, "do nothing more, the run is complete")]
    public void WhatMayFollow_NamesTheNextStageOrSaysTheRunIsComplete(int phase, string expected) =>
        Assert.Equal(expected, ((RunPhase)phase).WhatMayFollow());
}
