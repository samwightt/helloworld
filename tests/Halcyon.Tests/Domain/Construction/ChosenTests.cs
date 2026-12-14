using Halcyon.Domain;
using Halcyon.Domain.Construction;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Construction;

public class ChosenTests
{
    [Fact]
    public void Nothing_LacksItsPart() =>
        Assert.Same(GreetingPart.Recipient, Chosen<Recipient>.Nothing.Lacking(GreetingPart.Recipient));

    [Fact]
    public void Nothing_IsTheSameInstanceEveryTime() =>
        Assert.Same(Chosen<Recipient>.Nothing, Chosen<Recipient>.Nothing);

    [Fact]
    public void Of_LacksNothingAndHoldsTheValue()
    {
        var choice = Chosen<Recipient>.Of(Recipient.World);

        Assert.Null(choice.Lacking(GreetingPart.Recipient));
        Assert.Same(Recipient.World, choice.Value);
    }

    [Fact]
    public void Of_MakesASeparateChoiceEachTime() =>
        Assert.NotSame(Chosen<Recipient>.Of(Recipient.World), Chosen<Recipient>.Of(Recipient.World));

    [Fact]
    public void Of_RejectsNull() => Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Of(null!));

    [Fact]
    public void Value_OfNothingFailsClearly()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Chosen<Recipient>.Nothing.Value);

        Assert.Contains("Nothing has been chosen", failure.Message);
    }

    [Fact]
    public void Lacking_ReturnsThePartWhenNothingWasChosen() =>
        Assert.Same(GreetingPart.Salutation, Chosen<Salutation>.Nothing.Lacking(GreetingPart.Salutation));

    [Fact]
    public void Lacking_ReturnsNullOnceSomethingWasChosen() =>
        Assert.Null(Chosen<Recipient>.Of(Recipient.World).Lacking(GreetingPart.Recipient));

    [Fact]
    public void Lacking_RejectsANullPart() =>
        Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Nothing.Lacking(null!));

    [Fact]
    public void ValueOr_ReturnsTheChosenValue() =>
        Assert.Same(Recipient.World, Chosen<Recipient>.Of(Recipient.World).ValueOr(Breach.Of("unused")));

    [Fact]
    public void ValueOr_ReportsTheCallersBreachWhenNothingWasChosen()
    {
        var failure = Assert.Throws<InvalidOperationException>(
            () => Chosen<Recipient>.Nothing.ValueOr(Breach.Of("A greeting needs a recipient.")));

        Assert.Equal("A greeting needs a recipient.", failure.Message);
    }

    [Fact]
    public void ValueOr_RejectsANullBreach() =>
        Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Nothing.ValueOr(null!));

    [Fact]
    public void Lacking_OfAMadeChoiceStillRejectsANullPart() =>
        Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Of(Recipient.World).Lacking(null!));

    [Fact]
    public void ValueOr_OfAMadeChoiceStillRejectsANullBreach() =>
        Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Of(Recipient.World).ValueOr(null!));

    [Fact]
    public void Value_OfNothing_IsTheSameFailureWhateverTheType()
    {
        var recipient = Assert.Throws<InvalidOperationException>(() => Chosen<Recipient>.Nothing.Value);
        var salutation = Assert.Throws<InvalidOperationException>(() => Chosen<Salutation>.Nothing.Value);

        Assert.Equal(recipient.Message, salutation.Message);
    }

    [Fact]
    public void Require_OfAMadeChoice_ReturnsTheValue() =>
        Assert.Same(Recipient.World, Chosen<Recipient>.Of(Recipient.World).Require(GreetingPart.Recipient));

    [Fact]
    public void Require_OfNothing_FailsWithThePartsOwnRequirement()
    {
        var recipient = Assert.Throws<InvalidOperationException>(() => Chosen<Recipient>.Nothing.Require(GreetingPart.Recipient));
        var salutation = Assert.Throws<InvalidOperationException>(() => Chosen<Salutation>.Nothing.Require(GreetingPart.Salutation));

        Assert.Equal("A greeting needs a recipient.", recipient.Message);
        Assert.Equal("A greeting needs a salutation.", salutation.Message);
    }

    [Fact]
    public void Require_RejectsANullPartWhetherOrNotAnythingWasChosen()
    {
        Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Nothing.Require(null!));
        Assert.Throws<ArgumentNullException>(() => Chosen<Recipient>.Of(Recipient.World).Require(null!));
    }

    [Fact]
    public void IsMade_ReflectsWhetherAValueWasChosen()
    {
        Assert.False(Chosen<Recipient>.Nothing.IsMade);
        Assert.True(Chosen<Recipient>.Of(Recipient.World).IsMade);
    }
}
