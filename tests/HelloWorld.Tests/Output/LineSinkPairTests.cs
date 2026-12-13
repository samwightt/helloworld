using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class LineSinkPairTests
{
    [Fact]
    public void Create_BuildsOutputThenErrorSinksFromTheFactory()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var pair = LineSinkPair.Create(output, error, SynchronizedLineSinkFactory.Instance);
        pair.Output.WriteLine("o");
        pair.Error.WriteLine("e");

        Assert.Equal("o\n", output.ToString());
        Assert.Equal("e\n", error.ToString());
    }

    [Fact]
    public void Create_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => LineSinkPair.Create(new StringWriter(), new StringWriter(), null!));

    [Fact]
    public void Constructor_RejectsNullSinks()
    {
        var sink = TextWriterLineSink.Over(new StringWriter());

        Assert.Throws<ArgumentNullException>(() => new LineSinkPair(null!, sink));
        Assert.Throws<ArgumentNullException>(() => new LineSinkPair(sink, null!));
    }

    [Fact]
    public void ToTerminal_UsesThePairsSinks()
    {
        var output = TextWriterLineSink.Over(new StringWriter());
        var error = TextWriterLineSink.Over(new StringWriter());

        var terminal = new LineSinkPair(output, error).ToTerminal();

        Assert.Same(output, terminal.Output);
        Assert.Same(error, terminal.Error);
    }
}
