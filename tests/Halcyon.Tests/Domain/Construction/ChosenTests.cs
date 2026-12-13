using Halcyon.Domain;
using Halcyon.Domain.Construction;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Construction;

public class ChosenTests
{
    [Fact]
    public void Nothing_IsNotMade() => Assert.False(Chosen<Recipient>.Nothing.IsMade);

    [Fact]
    public void Of_IsMadeAndHoldsTheValue()
    {
        var choice = Chosen<Recipient>.Of(Recipient.World);

        Assert.True(choice.IsMade);
        Assert.Same(Recipient.World, choice.Value);
    }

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
}
