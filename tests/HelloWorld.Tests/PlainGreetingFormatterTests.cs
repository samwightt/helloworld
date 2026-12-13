namespace HelloWorld.Tests;

public class PlainGreetingFormatterTests
{
    [Fact]
    public void Format_RendersSalutationCommaRecipientBang() =>
        Assert.Equal("Howdy, Sam!", new PlainGreetingFormatter().Format(new Greeting(new Salutation("Howdy"), new Recipient("Sam"))));

    [Fact]
    public void Format_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => new PlainGreetingFormatter().Format(null!));
}
