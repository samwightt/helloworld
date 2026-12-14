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

    [Fact]
    public void RequirementOf_JoinsEveryPartIntoOneSentence() =>
        Assert.Equal("A greeting needs a salutation and a recipient.", GreetingPart.RequirementOf([GreetingPart.Salutation, GreetingPart.Recipient]));

    [Fact]
    public void RequirementOf_RejectsNoPartsAndNull()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GreetingPart.RequirementOf([]));
        Assert.Throws<ArgumentNullException>(() => GreetingPart.RequirementOf(null!));
    }

    [Fact]
    public void RequirementOf_NamesTheMissingPartList()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GreetingPart.RequirementOf(null!));
        Assert.Equal("parts", failure.ParamName);
        Assert.Contains("greeting requirement", failure.Message);
    }

    [Fact]
    public void RequirementOf_SaysTheListOfPartsWasEmpty() =>
        Assert.Contains("The parts of a greeting requirement must not be empty", Assert.Throws<ArgumentOutOfRangeException>(() => GreetingPart.RequirementOf([])).Message);
}
