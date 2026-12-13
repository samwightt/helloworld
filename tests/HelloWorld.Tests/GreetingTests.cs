namespace HelloWorld.Tests;

public class GreetingTests
{
    private static readonly Salutation Howdy = new("Howdy");
    private static readonly Recipient Sam = new("Sam");

    [Fact]
    public void Constructor_ExposesItsParts()
    {
        var greeting = new Greeting(Howdy, Sam);

        Assert.Equal(Howdy, greeting.Salutation);
        Assert.Equal(Sam, greeting.Recipient);
    }

    [Fact]
    public void Text_RendersSalutationAndRecipient() =>
        Assert.Equal("Howdy, Sam!", new Greeting(Howdy, Sam).Text);

    [Fact]
    public void Constructor_RejectsNullSalutation() =>
        Assert.Throws<ArgumentNullException>(() => new Greeting(null!, Sam));

    [Fact]
    public void Constructor_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new Greeting(Howdy, null!));

    [Fact]
    public void Greetings_WithSamePartsAreEqual() =>
        Assert.Equal(new Greeting(Howdy, Sam), new Greeting(new Salutation("Howdy"), new Recipient("Sam")));

    [Fact]
    public void Greetings_WithDifferentPartsAreNotEqual() =>
        Assert.NotEqual(new Greeting(Howdy, Sam), new Greeting(Howdy, Recipient.World));

    [Fact]
    public void ToString_ReturnsText() =>
        Assert.Equal("Howdy, Sam!", new Greeting(Howdy, Sam).ToString());
}
