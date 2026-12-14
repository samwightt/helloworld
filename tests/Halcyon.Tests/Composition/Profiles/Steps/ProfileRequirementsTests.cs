using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition.Decoration;
using Halcyon.Domain.Sources;
using Halcyon.Composition.Profiles;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Profiles;

public class ProfileRequirementsTests
{
    private static DeliveringStep Delivering() => new(Greeting.HelloWorld.ToSource());

    [Fact]
    public void Standard_RequiresDeliveryLayoutAndFailureHandling()
    {
        var missing = ProfileRequirements.Standard.MissingFrom(StepSequence.Empty);

        Assert.Equal(["IGreetingSource", "IGreetingFormatter", "FailureHandling"], missing);
    }

    [Fact]
    public void MissingFrom_ListsOnlyTheUndecidedAspects()
    {
        var steps = StepSequence.Empty.Then(Delivering());

        Assert.Equal(["IGreetingFormatter", "FailureHandling"], ProfileRequirements.Standard.MissingFrom(steps));
    }

    [Fact]
    public void Verify_OfACompleteProfile_ReturnsTheSameSequence()
    {
        var steps = StepSequence.Empty
            .Then(Delivering())
            .Then(new LayoutStep(GreetingLayout.Classic))
            .Then(new FailureHandlingStep(FailureHandling.Report));

        Assert.Same(steps, ProfileRequirements.Standard.Verify(steps));
    }

    [Fact]
    public void Verify_OfAnIncompleteProfile_NamesTheMissingAspects()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => ProfileRequirements.Standard.Verify(StepSequence.Empty.Then(Delivering())));

        Assert.Equal(
            "A profile must choose every required aspect. Missing: IGreetingFormatter, FailureHandling. Decided: IGreetingSource. Steps: DeliveringStep (IGreetingSource). 2 of 3 required aspects are undecided. IGreetingFormatter is decided by a LayoutStep. FailureHandling is decided by a FailureHandlingStep.",
            error.Message);
    }

    [Fact]
    public void Of_DemandsOnlyTheGivenAspects()
    {
        var requirements = ProfileRequirements.Of("IGreetingSource");

        Assert.Throws<InvalidOperationException>(() => requirements.Verify(StepSequence.Empty));
        Assert.Empty(requirements.MissingFrom(StepSequence.Empty.Then(Delivering())));
    }

    [Fact]
    public void Of_RejectsNull() => Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Of(null!));

    [Fact]
    public void MissingFrom_RejectsNull() => Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Standard.MissingFrom(null!));

    [Fact]
    public void Production_Profile_IsComplete() =>
        Assert.NotNull(Halcyon.Composition.Profiles.ApplicationProfile.Production);

    private static ApplicationBuilder NewBuilder() =>
        ApplicationBuilder.On(Halcyon.Output.Terminals.Terminal.Over(new StringWriter(), new StringWriter()));

    [Fact]
    public void Verify_OfABuilderMissingAspects_NamesThem()
    {
        var builder = NewBuilder().Then(Delivering());

        var error = Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Standard.Verify(builder, "Draft"));

        Assert.Equal(
            "A profile must choose every required aspect. Missing: IGreetingFormatter, FailureHandling. Profile: Draft. Decided: IGreetingSource (by DeliveringStep). 2 of 3 required aspects are undecided. IGreetingFormatter is decided by a LayoutStep. FailureHandling is decided by a FailureHandlingStep.",
            error.Message);
    }

    [Fact]
    public void Verify_OfAFullyDecidedBuilder_ReturnsTheSameBuilder()
    {
        var builder = NewBuilder()
            .Then(Delivering())
            .Then(new LayoutStep(GreetingLayout.Classic))
            .Then(new FailureHandlingStep(FailureHandling.Report));

        Assert.Same(builder, ProfileRequirements.Standard.Verify(builder, "Draft"));
    }

    [Fact]
    public void Verify_OfABuilderWhoseChoicesWereMadeWithoutSteps_StillDemandsTheSteps()
    {
        var builder = NewBuilder().HandlingFailures(FailureHandling.Report);

        Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Standard.Verify(builder, "Draft"));
    }

    [Fact]
    public void Verify_RejectsBlankProfileName() =>
        Assert.Throws<ArgumentException>(() => ProfileRequirements.Standard.Verify(NewBuilder(), " "));

    [Fact]
    public void Verify_RejectsNullBuilder() =>
        Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Standard.Verify(null!, "Draft"));

    [Fact]
    public void Production_Configure_DecidesEveryRequiredAspect()
    {
        var configured = ApplicationProfile.Production.Configure(NewBuilder());

        Assert.Empty(configured.Decided.Lacking(["IGreetingSource", "IGreetingFormatter", "FailureHandling"]));
    }

    [Fact]
    public void Production_Configure_RefusesABuilderThatAlreadyDecidedAnAspect() =>
        Assert.Throws<InvalidOperationException>(() => ApplicationProfile.Production.Configure(NewBuilder().Then(Delivering())));

    [Fact]
    public void Of_RefusesAnAspectRequiredTwiceAndNamesIt()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Of("A", "B", "A"));

        Assert.Contains("each aspect once", failure.Message);
        Assert.Contains("Repeated: A", failure.Message);
    }

    [Fact]
    public void Of_AcceptsDistinctAspectsAndNoAspects()
    {
        Assert.Empty(ProfileRequirements.Of().MissingFrom(StepSequence.Empty));
        Assert.Equal(["A", "B"], ProfileRequirements.Of("A", "B").MissingFrom(StepSequence.Empty));
    }

    [Fact]
    public void Of_RefusesABlankOrMissingAspectName()
    {
        Assert.Throws<ArgumentException>(() => ProfileRequirements.Of("A", " "));
        Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Of("A", null!));
    }

    [Fact]
    public void Verify_OfABuilderThatDecidedNothing_SaysSo()
    {
        var error = Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Standard.Verify(NewBuilder(), "Empty"));

        Assert.Contains("Profile: Empty. Decided: nothing. ", error.Message);
        Assert.EndsWith("3 of 3 required aspects are undecided. IGreetingSource is decided by a DeliveringStep. IGreetingFormatter is decided by a LayoutStep. FailureHandling is decided by a FailureHandlingStep.", error.Message);
    }

    [Fact]
    public void Verify_OfAnEmptySequence_SaysNothingWasDecided()
    {
        var error = Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Standard.Verify(StepSequence.Empty));

        Assert.Contains("Decided: nothing. Steps: no steps. 3 of 3 required aspects are undecided. IGreetingSource is decided by a DeliveringStep.", error.Message);
    }

    [Fact]
    public void Verify_OfAnAspectNoStepIsKnownToDecide_SaysSo()
    {
        var error = Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Of("Mystery").Verify(StepSequence.Empty));

        Assert.EndsWith("1 of 1 required aspect is undecided. No known step decides Mystery.", error.Message);
    }

    [Fact]
    public void Verify_OnlySuggestsAStepForTheAspectsThatAreMissing()
    {
        var steps = StepSequence.Empty.Then(Delivering()).Then(new LayoutStep(GreetingLayout.Classic));

        var error = Assert.Throws<InvalidOperationException>(() => ProfileRequirements.Standard.Verify(steps));

        Assert.EndsWith("1 of 3 required aspects is undecided. FailureHandling is decided by a FailureHandlingStep.", error.Message);
        Assert.DoesNotContain("is decided by a DeliveringStep", error.Message);
    }

    [Fact]
    public void NullArguments_SayWhatWasMissing()
    {
        var steps = Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Standard.MissingFrom(null!));
        var builder = Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Standard.Verify(null!, "Draft"));

        Assert.Contains("no step sequence", steps.Message);
        Assert.Contains("cannot be verified without the builder it configured", builder.Message);
    }

    [Fact]
    public void Of_NamesTheMissingAspectList()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ProfileRequirements.Of(null!));
        Assert.Equal("required", failure.ParamName);
        Assert.Contains("aspects it requires", failure.Message);
    }

    [Fact]
    public void BlankAspect_SaysWhichKindOfThingWasBlank()
    {
        var failure = Assert.Throws<ArgumentException>(() => ProfileRequirements.Of("layout", " "));
        Assert.Equal("required", failure.ParamName);
        Assert.Contains("A required aspect cannot be blank", failure.Message);
    }
}
