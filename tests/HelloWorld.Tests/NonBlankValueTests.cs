namespace HelloWorld.Tests;

public class NonBlankValueTests
{
    [Fact]
    public void DifferentSubtypes_WithSameText_AreNotEqual() =>
        Assert.NotEqual<object>(new Recipient("Sam"), new Salutation("Sam"));

    [Fact]
    public void Subtypes_AreValueObjects() =>
        Assert.IsAssignableFrom<NonBlankValue>(Recipient.World);
}
