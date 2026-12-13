using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class GreeterTests
{
    [Fact]
    public void Greet_UsesHelloByDefault() =>
        Assert.Equal(new Greeting(Salutation.Hello, Recipient.World), new Greeter().Greet(Recipient.World));

    [Fact]
    public void Greet_UsesGivenSalutation() =>
        Assert.Equal(new Greeting(new Salutation("Howdy"), new Recipient("Sam")), new Greeter(new Salutation("Howdy")).Greet(new Recipient("Sam")));

    [Theory]
    [InlineData("Sam")]
    [InlineData("C#")]
    public void Greet_GreetsGivenRecipient(string name) =>
        Assert.Equal(new Greeting(Salutation.Hello, new Recipient(name)), new Greeter().Greet(new Recipient(name)));

    [Fact]
    public void Greet_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter().Greet(null!));

    [Fact]
    public void Constructor_RejectsNullSalutation() =>
        Assert.Throws<ArgumentNullException>(() => new Greeter(null!));
}
