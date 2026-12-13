namespace HelloWorld.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_UsesDefaultSalutation() =>
        Assert.Equal("Hello, World!", new Greeter().Greet(Recipient.World));

    [Fact]
    public void Greet_UsesCustomSalutation() =>
        Assert.Equal("Howdy, Sam!", new Greeter("Howdy").Greet(new Recipient("Sam")));

    [Theory]
    [InlineData("Sam", "Hello, Sam!")]
    [InlineData("C#", "Hello, C#!")]
    public void Greet_GreetsGivenRecipient(string name, string expected) =>
        Assert.Equal(expected, new Greeter().Greet(new Recipient(name)));

    [Fact]
    public void Greet_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter().Greet(null!));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_RejectsBlankSalutation(string salutation) =>
        Assert.Throws<ArgumentException>(() => new Greeter(salutation));

    [Fact]
    public void Constructor_RejectsNullSalutation() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter(null!));
}
