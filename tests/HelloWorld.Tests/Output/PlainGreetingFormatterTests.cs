using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class PlainGreetingFormatterTests
{
    [Fact]
    public void Format_RendersSalutationCommaRecipientBang() =>
        Assert.Equal("Howdy, Sam!", new PlainGreetingFormatter().Format(new Greeting(new Salutation("Howdy"), new Recipient("Sam"))));

    [Fact]
    public void Format_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => new PlainGreetingFormatter().Format(null!));

    [Fact]
    public void Format_UsesTheGivenLayout() =>
        Assert.Equal("Howdy - Sam.", new PlainGreetingFormatter(new GreetingLayout(" - ", "."))
            .Format(new Greeting(new Salutation("Howdy"), new Recipient("Sam"))));

    [Fact]
    public void Constructor_RejectsNullLayout() =>
        Assert.Throws<ArgumentNullException>(() => new PlainGreetingFormatter(null!));
}
