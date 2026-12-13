using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Composition.Profiles;

public class DecidedAspectsTests
{
    private sealed class NoSource : IGreetingSource
    {
        public Halcyon.Domain.Greeting Next() => throw new InvalidOperationException();
    }

    private static DeliveringStep Delivering() => new(new NoSource());

    [Fact]
    public void None_HasDecidedNothing() => Assert.False(DecidedAspects.None.Contains("IGreetingSource"));

    [Fact]
    public void Including_RecordsTheStepsAspectsWithoutChangingTheOriginal()
    {
        var decided = DecidedAspects.None.Including(Delivering());

        Assert.True(decided.Contains("IGreetingSource"));
        Assert.False(DecidedAspects.None.Contains("IGreetingSource"));
    }

    [Fact]
    public void Admit_AcceptsAStepWhoseAspectsAreUndecided() =>
        DecidedAspects.None.Including(Delivering()).Admit(new FailureHandlingStep(FailureHandling.Report));

    [Fact]
    public void Admit_RefusesAStepWhoseAspectIsDecided()
    {
        var decided = DecidedAspects.None.Including(Delivering());

        Assert.Throws<InvalidOperationException>(() => decided.Admit(Delivering()));
    }

    [Fact]
    public void Guards_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Admit(null!));
        Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Including(null!));
    }
}
