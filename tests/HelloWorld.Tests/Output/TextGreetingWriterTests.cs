using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class TextGreetingWriterTests
{
    [Fact]
    public void Write_WritesGreetingTextAsLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextGreetingWriter(output).Write(new Greeting(new Salutation("hi"), new Recipient("you")));

        Assert.Equal("hi, you!\n", output.ToString());
    }

    [Fact]
    public void Write_AppendsEachGreetingOnItsOwnLine()
    {
        var output = new StringWriter { NewLine = "\n" };
        var writer = new TextGreetingWriter(output);

        writer.Write(new Greeting(new Salutation("one"), Recipient.World));
        writer.Write(new Greeting(new Salutation("two"), Recipient.World));

        Assert.Equal("one, World!\ntwo, World!\n", output.ToString());
    }

    [Fact]
    public void Write_UsesTheGivenFormatter()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextGreetingWriter(output, new ShoutingFormatter()).Write(new Greeting(new Salutation("hi"), Recipient.World));

        Assert.Equal("HI WORLD\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(new StringWriter(), null!));

    private sealed class ShoutingFormatter : IGreetingFormatter
    {
        public string Format(Greeting greeting) => $"{greeting.Salutation} {greeting.Recipient}".ToUpperInvariant();
    }

    [Fact]
    public void Write_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(new StringWriter()).Write(null!));

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(null!));
}
