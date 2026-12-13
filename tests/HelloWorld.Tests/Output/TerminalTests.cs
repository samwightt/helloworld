using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class TerminalTests
{
    [Fact]
    public void Over_RoutesOutputAndErrorToTheirWriters()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var terminal = Terminal.Over(output, error);
        terminal.Output.WriteLine("out");
        terminal.Error.WriteLine("err");

        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void GreetingWriter_WritesClassicGreetingsToOutputOnly()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        Terminal.Over(output, error).GreetingWriter().Write(Greeting.HelloWorld);

        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void Standard_CreatesATerminal() =>
        Assert.NotNull(Terminal.Standard());

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new Terminal(null!, new TextWriterLineSink(new StringWriter())));

    [Fact]
    public void Constructor_RejectsNullError() =>
        Assert.Throws<ArgumentNullException>(() => new Terminal(new TextWriterLineSink(new StringWriter()), null!));

    [Fact]
    public void Over_RejectsNullWriters()
    {
        Assert.Throws<ArgumentNullException>(() => Terminal.Over(null!, new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => Terminal.Over(new StringWriter(), null!));
    }
}
