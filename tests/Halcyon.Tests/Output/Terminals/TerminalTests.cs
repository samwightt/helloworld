using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals;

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

    [Fact]
    public void GreetingWriter_WithAFormatter_UsesItOnTheOutputOnly()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        Terminal.Over(output, error).GreetingWriter(new GreetingLayout(" - ", "?")).Write(Greeting.HelloWorld);

        Assert.Equal("Hello - World?\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void GreetingWriter_WithoutAFormatter_IsTheClassicLayout()
    {
        var withDefault = new StringWriter { NewLine = "\n" };
        var withClassic = new StringWriter { NewLine = "\n" };

        Terminal.Over(withDefault, new StringWriter()).GreetingWriter().Write(Greeting.HelloWorld);
        Terminal.Over(withClassic, new StringWriter()).GreetingWriter(GreetingLayout.Classic).Write(Greeting.HelloWorld);

        Assert.Equal(withClassic.ToString(), withDefault.ToString());
    }

    [Fact]
    public void GreetingWriter_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() =>
            Terminal.Over(new StringWriter(), new StringWriter()).GreetingWriter(null!));

    [Fact]
    public void Over_Pair_ExposesThePairsSinks()
    {
        var output = TextWriterLineSink.Over(new StringWriter());
        var error = TextWriterLineSink.Over(new StringWriter());

        var terminal = Terminal.Over(new LineSinkPair(output, error));

        Assert.Same(output, terminal.Output);
        Assert.Same(error, terminal.Error);
    }

    [Fact]
    public void Over_Pair_RejectsNull() => Assert.Throws<ArgumentNullException>(() => Terminal.Over((LineSinkPair)null!));

    [Fact]
    public void Constructor_StillRejectsNullSinksAndExposesTheGivenOnes()
    {
        var sink = TextWriterLineSink.Over(new StringWriter());

        Assert.Throws<ArgumentNullException>(() => new Terminal(null!, sink));
        Assert.Throws<ArgumentNullException>(() => new Terminal(sink, null!));
        Assert.Same(sink, new Terminal(sink, sink).Output);
    }

    [Fact]
    public void Over_NamesTheMissingSinks()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Terminal.Over((LineSinkPair)null!));

        Assert.Contains("cannot be opened over missing sinks", failure.Message);
    }
}
