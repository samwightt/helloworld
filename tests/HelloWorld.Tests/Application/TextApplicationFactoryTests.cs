using HelloWorld.Application;
using HelloWorld.Domain;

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
    public void Create_UsesTheGivenGreeterAndRecipient()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextApplicationFactory(output, new Greeter(new Salutation("Howdy")), new Recipient("Sam")).Create().Run();

        Assert.Equal("Howdy, Sam!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullGreeter() =>
        Assert.Throws<ArgumentNullException>(() => new TextApplicationFactory(new StringWriter(), null!, Recipient.World));

    [Fact]
    public void Constructor_RejectsNullRecipient() =>
        Assert.Throws<ArgumentNullException>(() => new TextApplicationFactory(new StringWriter(), new Greeter(), null!));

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
