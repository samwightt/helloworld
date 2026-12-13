using Halcyon.Domain.Construction;

namespace Halcyon.Tests.Domain.Construction;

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
    public void Requirement_SaysTheGreetingNeedsThePart()
    {
        Assert.Equal("A greeting needs a salutation.", GreetingPart.Salutation.Requirement());
        Assert.Equal("A greeting needs a recipient.", GreetingPart.Recipient.Requirement());
    }

    [Fact]
    public void ToString_IsTheName() => Assert.Equal("recipient", GreetingPart.Recipient.ToString());
}
