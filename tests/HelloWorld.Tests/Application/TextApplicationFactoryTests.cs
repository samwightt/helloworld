using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Application;

public class TextApplicationFactoryTests
{
    [Fact]
    public void Create_ProducesAnAppThatWritesHelloWorldToTheOutput()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextApplicationFactory(output).Create().Run();

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Create_UsesTheGivenSource()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = new RecipientGreetingSource(new Greeter(new Salutation("Howdy")), new Recipient("Sam"));

        new TextApplicationFactory(output, source, new PlainGreetingFormatter()).Create().Run();

        Assert.Equal("Howdy, Sam!\n", output.ToString());
    }

    [Fact]
    public void Create_UsesTheGivenFormatter()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = new RecipientGreetingSource(new Greeter(), Recipient.World);

        new TextApplicationFactory(output, source, new ShoutingFormatter()).Create().Run();

        Assert.Equal("HELLO WORLD\n", output.ToString());
    }

    private sealed class ShoutingFormatter : IGreetingFormatter
    {
        public string Format(Greeting greeting) => $"{greeting.Salutation} {greeting.Recipient}".ToUpperInvariant();
    }

    private static readonly RecipientGreetingSource AnySource = new(new Greeter(), Recipient.World);

    [Fact]
    public void Constructor_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => new TextApplicationFactory(new StringWriter(), null!, new PlainGreetingFormatter()));

    [Fact]
    public void Constructor_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => new TextApplicationFactory(new StringWriter(), AnySource, null!));

    [Fact]
    public void Create_ReturnsAFreshAppEachTime()
    {
        var factory = new TextApplicationFactory(new StringWriter());

        Assert.NotSame(factory.Create(), factory.Create());
    }

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new TextApplicationFactory(null!));
}
