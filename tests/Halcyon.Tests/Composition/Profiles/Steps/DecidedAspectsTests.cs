using Halcyon.Composition.Profiles.Steps;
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

        var error = Assert.Throws<InvalidOperationException>(() => decided.Admit(Delivering()));

        Assert.EndsWith("Already decided: IGreetingSource.", error.Message);
    }

    [Fact]
    public void Guards_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Admit(null!));
        Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Including(null!));
    }

    [Fact]
    public void Lacking_ListsOnlyUndecidedAspectsInTheOrderGiven()
    {
        var decided = DecidedAspects.None.Including(Delivering());

        Assert.Equal(["FailureHandling", "Other"], decided.Lacking(["FailureHandling", "IGreetingSource", "Other"]));
    }

    [Fact]
    public void Lacking_RejectsNull() => Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Lacking(null!));

    [Fact]
    public void Describe_SaysNothingWhenNothingIsDecided() => Assert.Equal("nothing", DecidedAspects.None.Describe());

    [Fact]
    public void Describe_ListsDecidedAspectsAlphabetically()
    {
        var decided = DecidedAspects.None.Including(Delivering()).Including(new LayoutStep(Halcyon.Output.Formatting.GreetingLayout.Classic));

        Assert.Equal("IGreetingFormatter, IGreetingSource", decided.Describe());
    }

    [Fact]
    public void Names_ExposesTheDecidedAspects() =>
        Assert.Equal(["IGreetingSource"], DecidedAspects.None.Including(Delivering()).Names);
}
