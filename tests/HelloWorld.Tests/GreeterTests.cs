namespace HelloWorld.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_UsesHelloByDefault() =>
        Assert.Equal(new Greeting("Hello, World!"), new Greeter().Greet(Recipient.World));

    [Fact]
    public void Greet_UsesGivenSalutation() =>
        Assert.Equal(new Greeting("Howdy, Sam!"), new Greeter(new Salutation("Howdy")).Greet(new Recipient("Sam")));

    [Theory]
    [InlineData("Sam", "Hello, Sam!")]
    [InlineData("C#", "Hello, C#!")]
    public void Greet_GreetsGivenRecipient(string name, string expected) =>
        Assert.Equal(new Greeting(expected), new Greeter().Greet(new Recipient(name)));

    [Fact]
    public void Greet_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter().Greet(null!));

    [Fact]
    public void Constructor_RejectsNullSalutation() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter(null!));
}
