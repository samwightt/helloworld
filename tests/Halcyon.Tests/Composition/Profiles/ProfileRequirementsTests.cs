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
            "A profile must choose every required aspect. Missing: IGreetingFormatter, FailureHandling.",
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
}
