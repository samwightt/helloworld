using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Decorators;

namespace Halcyon.Tests.Output.Terminals;

public class StreamTerminalSourceTests
{
    [Fact]
    public void Open_WritesOutputAndErrorToTheirStreams()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var terminal = StreamTerminalSource.Over(new StreamPair(output, error)).Open();
        terminal.Output.WriteLine("out");
        terminal.Error.WriteLine("err");

        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void Open_GivesSerialisedFlushingSinks()
    {
        var output = new StringWriter();

        var terminal = StreamTerminalSource.Over(new StreamPair(output, new StringWriter())).Open();

        Assert.IsType<SynchronizedLineSink>(terminal.Output);
    }

    [Fact]
    public void Open_CanBeRepeatedOverTheSameStreams()
    {
        var output = new StringWriter { NewLine = "\n" };
        var source = StreamTerminalSource.Over(new StreamPair(output, new StringWriter()));

        source.Open().Output.WriteLine("a");
        source.Open().Output.WriteLine("b");

        Assert.Equal("a\nb\n", output.ToString());
    }

    [Fact]
    public void Over_RejectsNullStreams() =>
        Assert.Throws<ArgumentNullException>(() => StreamTerminalSource.Over(null!));

    [Fact]
    public void ItIsATerminalSourceTheTerminalCanBeOpenedFrom()
    {
        var output = new StringWriter { NewLine = "\n" };

        var terminal = Terminal.From(StreamTerminalSource.Over(new StreamPair(output, new StringWriter())));
        terminal.Output.WriteLine("x");

        Assert.Equal("x\n", output.ToString());
    }

    [Fact]
    public void AsSource_OpensTerminalsOverThePair()
    {
        var output = new StringWriter { NewLine = "\n" };

        new StreamPair(output, new StringWriter()).AsSource().Open().Output.WriteLine("hi");

        Assert.Equal("hi\n", output.ToString());
    }

    [Fact]
    public void AsSource_IsAStreamTerminalSource() =>
        Assert.IsType<StreamTerminalSource>(new StreamPair(new StringWriter(), new StringWriter()).AsSource());
}
