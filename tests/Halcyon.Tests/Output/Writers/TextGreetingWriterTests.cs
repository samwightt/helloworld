using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Output.Writers;

public class TextGreetingWriterTests
{
    [Fact]
    public void Write_WritesGreetingTextAsLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextGreetingWriter(new TextWriterLineSink(output)).Write(new Greeting(new Salutation("hi"), new Recipient("you")));

        Assert.Equal("hi, you!\n", output.ToString());
    }

    [Fact]
    public void Write_AppendsEachGreetingOnItsOwnLine()
    {
        var output = new StringWriter { NewLine = "\n" };
        var writer = new TextGreetingWriter(new TextWriterLineSink(output));

        writer.Write(new Greeting(new Salutation("one"), Recipient.World));
        writer.Write(new Greeting(new Salutation("two"), Recipient.World));

        Assert.Equal("one, World!\ntwo, World!\n", output.ToString());
    }

    [Fact]
    public void Write_UsesTheGivenFormatter()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextGreetingWriter(new TextWriterLineSink(output), new ShoutingFormatter()).Write(new Greeting(new Salutation("hi"), Recipient.World));

        Assert.Equal("HI WORLD\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(new TextWriterLineSink(new StringWriter()), null!));

    private sealed class ShoutingFormatter : IGreetingFormatter
    {
        public string Format(Greeting greeting) => $"{greeting.Salutation} {greeting.Recipient}".ToUpperInvariant();
    }

    [Fact]
    public void Write_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(new TextWriterLineSink(new StringWriter())).Write(null!));

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(null!));

    private sealed class ListSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void Write_SendsOneFormattedLineToAnyLineSink()
    {
        var sink = new ListSink();

        new TextGreetingWriter(sink).Write(new Greeting(Salutation.Hello, Recipient.World));

        Assert.Equal(["Hello, World!"], sink.Lines);
    }

    [Fact]
    public void To_WritesGreetingsLaidOutByTheGivenFormatter()
    {
        var output = new StringWriter { NewLine = "\n" };

        TextGreetingWriter.To(TextWriterLineSink.Over(output), new GreetingLayout(" ~ ", ".")).Write(Greeting.HelloWorld);

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void To_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => TextGreetingWriter.To(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => TextGreetingWriter.To(TextWriterLineSink.Over(new StringWriter()), null!));
    }
}
