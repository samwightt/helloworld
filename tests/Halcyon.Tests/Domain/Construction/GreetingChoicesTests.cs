using Halcyon.Domain;
using Halcyon.Domain.Construction;

namespace Halcyon.Tests.Domain.Construction;

public class GreetingChoicesTests
{
    [Fact]
    public void None_LacksTheSalutationFirst() =>
        Assert.Equal(GreetingPart.Salutation, GreetingChoices.None.MissingPart());

    [Fact]
    public void Saying_LeavesTheRecipientMissing() =>
        Assert.Equal(GreetingPart.Recipient, GreetingChoices.None.Saying(Salutation.Hello).MissingPart());

    [Fact]
    public void To_LeavesTheSalutationMissing() =>
        Assert.Equal(GreetingPart.Salutation, GreetingChoices.None.To(Recipient.World).MissingPart());

    [Fact]
    public void BothChosen_MissNothing() =>
        Assert.Null(GreetingChoices.None.Saying(Salutation.Hello).To(Recipient.World).MissingPart());

    [Fact]
    public void Steps_DoNotChangeTheChoicesTheyStartFrom()
    {
        var start = GreetingChoices.None;

        start.Saying(Salutation.Hello).To(Recipient.World);

        Assert.Equal(GreetingPart.Salutation, start.MissingPart());
    }

    [Fact]
    public void ToGreeting_MakesTheChosenGreeting() =>
        Assert.Equal(
            Greeting.Of(new Salutation("Howdy"), new Recipient("Sam")),
            GreetingChoices.None.Saying(new Salutation("Howdy")).To(new Recipient("Sam")).ToGreeting());

    [Fact]
    public void ToGreeting_NamesTheFirstMissingPart()
    {
        var noSalutation = Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.To(Recipient.World).ToGreeting());
        var noRecipient = Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.Saying(Salutation.Hello).ToGreeting());

        Assert.Equal("A greeting needs a salutation. So far, the recipient is \"World\" (the default).", noSalutation.Message);
        Assert.Equal("A greeting needs a recipient. So far, the salutation is \"Hello\" (the default).", noRecipient.Message);
    }

    [Fact]
    public void Steps_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingChoices.None.Saying(null!));
        Assert.Throws<ArgumentNullException>(() => GreetingChoices.None.To(null!));
    }

    [Fact]
    public void Of_ChoosesBothParts() =>
        Assert.Null(GreetingChoices.Of(Salutation.Hello, Recipient.World).MissingPart());

    [Fact]
    public void Of_MakesTheSameGreetingAsTheStepsDo() =>
        Assert.Equal(
            GreetingChoices.None.Saying(new Salutation("Howdy")).To(new Recipient("Sam")).ToGreeting(),
            GreetingChoices.Of(new Salutation("Howdy"), new Recipient("Sam")).ToGreeting());

    [Fact]
    public void Of_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingChoices.Of(null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => GreetingChoices.Of(Salutation.Hello, null!));
    }

    [Fact]
    public void RequireComplete_ReturnsTheSameChoicesWhenBothAreChosen()
    {
        var choices = GreetingChoices.Of(Salutation.Hello, Recipient.World);

        Assert.Same(choices, choices.RequireComplete());
    }

    [Fact]
    public void RequireComplete_NamesEveryMissingPart()
    {
        var noSalutation = Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.To(Recipient.World).RequireComplete());
        var noRecipient = Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.Saying(Salutation.Hello).RequireComplete());
        var neither = Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.RequireComplete());

        Assert.Equal("A greeting needs a salutation. So far, the recipient is \"World\" (the default).", noSalutation.Message);
        Assert.Equal("A greeting needs a recipient. So far, the salutation is \"Hello\" (the default).", noRecipient.Message);
        Assert.Equal("A greeting needs a salutation and a recipient. Nothing has been chosen yet.", neither.Message);
    }

    [Fact]
    public void IsComplete_IsFalseUntilBothPartsAreChosen()
    {
        Assert.False(GreetingChoices.None.IsComplete());
        Assert.False(GreetingChoices.None.Saying(Salutation.Hello).IsComplete());
        Assert.False(GreetingChoices.None.To(Recipient.World).IsComplete());
    }

    [Fact]
    public void IsComplete_IsTrueWhenBothPartsAreChosen() =>
        Assert.True(GreetingChoices.Of(Salutation.Hello, Recipient.World).IsComplete());

    [Fact]
    public void IsComplete_AgreesWithMissingPart()
    {
        var choices = GreetingChoices.None.Saying(Salutation.Hello);

        Assert.Equal(choices.MissingPart() is null, choices.IsComplete());
    }

    [Fact]
    public void ChosenParts_AreTheOnesChosen()
    {
        var choices = GreetingChoices.Of(Salutation.Hello, Recipient.World);

        Assert.Same(Salutation.Hello, choices.ChosenSalutation());
        Assert.Same(Recipient.World, choices.ChosenRecipient());
    }

    [Fact]
    public void ChosenParts_RejectChoicesNotMade()
    {
        Assert.Equal("A greeting needs a salutation.", Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.ChosenSalutation()).Message);
        Assert.Equal("A greeting needs a recipient.", Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.ChosenRecipient()).Message);
    }

    [Fact]
    public void Standard_ChoosesHelloAndWorld()
    {
        var standard = GreetingChoices.Standard();

        Assert.Same(Salutation.Hello, standard.ChosenSalutation());
        Assert.Same(Recipient.World, standard.ChosenRecipient());
    }

    [Fact]
    public void Standard_IsComplete() => Assert.True(GreetingChoices.Standard().IsComplete());

    [Fact]
    public void Standard_MakesTheDefaultGreeting() =>
        Assert.Equal(Greeting.HelloWorld, GreetingChoices.Standard().ToGreeting());

    [Fact]
    public void MissingParts_ListsEveryPartNotYetChosenInOrder()
    {
        Assert.Equal([GreetingPart.Salutation, GreetingPart.Recipient], GreetingChoices.None.MissingParts());
        Assert.Equal([GreetingPart.Recipient], GreetingChoices.None.Saying(Salutation.Hello).MissingParts());
        Assert.Empty(GreetingChoices.Standard().MissingParts());
    }

    [Fact]
    public void ToGreeting_WithNothingChosen_NamesBothMissingParts()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.ToGreeting());

        Assert.Equal("A greeting needs a salutation and a recipient. Nothing has been chosen yet.", failure.Message);
    }

    [Fact]
    public void RequireComplete_WithNothingChosen_NamesBothMissingParts() =>
        Assert.Equal(
            "A greeting needs a salutation and a recipient. Nothing has been chosen yet.",
            Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.RequireComplete()).Message);

    [Fact]
    public void Describe_JoinsEverythingChosen() =>
        Assert.Equal("So far, the salutation is \"Hello\" (the default) and the recipient is \"World\" (the default).", GreetingChoices.Standard().Describe());

    [Fact]
    public void Describe_MarksOnlyTheStandardChoicesAsDefaults() =>
        Assert.Equal(
            "So far, the salutation is \"Hi\" and the recipient is \"World\" (the default).",
            GreetingChoices.None.Saying(new Salutation("Hi")).To(Recipient.World).Describe());
}
