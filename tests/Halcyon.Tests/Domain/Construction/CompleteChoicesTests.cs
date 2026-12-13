using Halcyon.Domain;
using Halcyon.Domain.Construction;

namespace Halcyon.Tests.Domain.Construction;

public class CompleteChoicesTests
{
    [Fact]
    public void ToGreeting_GreetsTheRecipientWithTheSalutation()
    {
        var greeting = CompleteChoices.Of(new Salutation("Hi"), new Recipient("Bob")).ToGreeting();

        Assert.Equal(new Salutation("Hi"), greeting.Salutation);
        Assert.Equal(new Recipient("Bob"), greeting.Recipient);
    }

    [Fact]
    public void Of_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => CompleteChoices.Of(null!, Recipient.World));
        Assert.Throws<ArgumentNullException>(() => CompleteChoices.Of(Salutation.Hello, null!));
    }

    [Fact]
    public void ToComplete_OfStandardChoices_IsHelloWorld() =>
        Assert.Equal(Greeting.HelloWorld, GreetingChoices.Standard().ToComplete().ToGreeting());

    [Fact]
    public void ToComplete_OfIncompleteChoices_Throws() =>
        Assert.Throws<InvalidOperationException>(() => GreetingChoices.None.ToComplete());
}
