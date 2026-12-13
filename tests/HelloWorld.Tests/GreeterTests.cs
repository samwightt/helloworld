namespace HelloWorld.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_UsesDefaultSalutation() =>
        Assert.Equal("Hello, World!", new Greeter().Greet("World"));

    [Fact]
    public void Greet_UsesCustomSalutation() =>
        Assert.Equal("Howdy, Sam!", new Greeter("Howdy").Greet("Sam"));

    [Theory]
    [InlineData("Sam", "Hello, Sam!")]
    [InlineData("C#", "Hello, C#!")]
    public void Greet_GreetsGivenRecipient(string recipient, string expected) =>
        Assert.Equal(expected, new Greeter().Greet(recipient));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Greet_RejectsBlankRecipient(string recipient) =>
        Assert.Throws<ArgumentException>(() => new Greeter().Greet(recipient));

    [Fact]
    public void Greet_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter().Greet(null!));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_RejectsBlankSalutation(string salutation) =>
        Assert.Throws<ArgumentException>(() => new Greeter(salutation));
}
