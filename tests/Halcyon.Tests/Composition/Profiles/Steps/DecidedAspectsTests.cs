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

        Assert.EndsWith("Already decided: IGreetingSource (already chosen by DeliveringStep).", error.Message);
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

    [Fact]
    public void Provenance_NamesTheStepThatDecidedEachAspectInAlphabeticalOrder()
    {
        var decided = DecidedAspects.None.Including(Delivering()).Including(new LayoutStep(Halcyon.Output.Formatting.GreetingLayout.Classic));

        Assert.Equal("IGreetingFormatter (by LayoutStep), IGreetingSource (by DeliveringStep)", decided.Provenance());
        Assert.Equal("nothing", DecidedAspects.None.Provenance());
    }

    [Fact]
    public void Including_KeepsTheFirstDeciderOfAnAspect()
    {
        var decided = DecidedAspects.None.Including(Delivering()).Including(Delivering());

        Assert.Equal("IGreetingSource (by DeliveringStep)", decided.Provenance());
        Assert.Single(decided.Names);
    }

    [Fact]
    public void Contains_AndLacking_ReportTheAspectsNotDecided()
    {
        var decided = DecidedAspects.None.Including(Delivering());

        Assert.True(decided.Contains("IGreetingSource"));
        Assert.False(decided.Contains("IGreetingFormatter"));
        Assert.Equal(["IGreetingFormatter"], decided.Lacking(["IGreetingSource", "IGreetingFormatter"]));
    }

    private sealed class AspectsStep(params string[] aspects) : IProfileStep
    {
        public IReadOnlyCollection<string> Aspects { get; } = aspects;

        public ApplicationBuilder Apply(ApplicationBuilder builder) => builder;
    }

    [Fact]
    public void Admit_RefusesAStepThatNamesAnAspectTwice()
    {
        var error = Assert.Throws<InvalidOperationException>(() => DecidedAspects.None.Admit(new AspectsStep("a", "b", "a")));

        Assert.Equal("A profile step may name each aspect it decides once. Repeated: a. Step: AspectsStep.", error.Message);
    }

    [Fact]
    public void Including_AcceptsTheMostAspectsAndRefusesOneMore()
    {
        var full = DecidedAspects.None.Including(new AspectsStep(Enumerable.Range(1, DecidedAspects.MostAspects).Select(i => $"a{i}").ToArray()));

        var error = Assert.Throws<InvalidOperationException>(() => full.Including(new AspectsStep("extra")));

        Assert.Equal(16, full.Names.Count);
        Assert.StartsWith("A builder may have at most 16 aspects decided, but AspectsStep would make it 17. Decided: a1 (by AspectsStep)", error.Message);
    }

    [Fact]
    public void NullArguments_SayWhatTheyWereFor()
    {
        var lacking = Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Lacking(null!));
        var admit = Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Admit(null!));
        var including = Assert.Throws<ArgumentNullException>(() => DecidedAspects.None.Including(null!));

        Assert.Contains("no list of required aspects", lacking.Message);
        Assert.Contains("to record which aspect it decides", admit.Message);
        Assert.Contains("which aspect the decided ones now include", including.Message);
    }
}
