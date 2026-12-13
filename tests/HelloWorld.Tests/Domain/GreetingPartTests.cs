using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class GreetingPartTests
{
    [Fact]
    public void ThePartsAreNamedForTheirRoleInAGreeting()
    {
        Assert.Equal("salutation", GreetingPart.Salutation.Name);
        Assert.Equal("recipient", GreetingPart.Recipient.Name);
    }

    [Fact]
    public void ThePartsAreDistinct() => Assert.NotEqual(GreetingPart.Salutation, GreetingPart.Recipient);

    [Fact]
    public void LackedBy_ReturnsThePartWhenNothingWasChosen() =>
        Assert.Same(GreetingPart.Salutation, GreetingPart.Salutation.LackedBy(null));

    [Fact]
    public void LackedBy_ReturnsNullOnceSomethingWasChosen() =>
        Assert.Null(GreetingPart.Recipient.LackedBy(Recipient.World));

    [Fact]
    public void Requirement_SaysTheGreetingNeedsThePart()
    {
        Assert.Equal("A greeting needs a salutation.", GreetingPart.Salutation.Requirement());
        Assert.Equal("A greeting needs a recipient.", GreetingPart.Recipient.Requirement());
    }

    [Fact]
    public void ToString_IsTheName() => Assert.Equal("recipient", GreetingPart.Recipient.ToString());
}
