using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Tests.Output.Terminals.Sources;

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

    private sealed class MarkingFactory : Halcyon.Output.Sinks.Factories.ILineSinkFactory
    {
        public int Created { get; private set; }

        public ILineSink Create(TextWriter writer)
        {
            Created++;
            return TextWriterLineSink.Over(writer);
        }
    }

    private sealed class NullFactory : Halcyon.Output.Sinks.Factories.ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer) => null!;
    }

    [Fact]
    public void Open_CreatesTheOutputSinkAtOnceAndTheErrorSinkOnFirstUseThroughTheSourcesFactory()
    {
        var output = new StringWriter { NewLine = "\n" };
        var factory = new MarkingFactory();

        var terminal = StreamTerminalSource.Over(new StreamPair(output, new StringWriter()), factory).Open();
        terminal.Output.WriteLine("hi");
        Assert.Equal(1, factory.Created);

        terminal.Error.WriteLine("oops");

        Assert.Equal(2, factory.Created);
        Assert.Equal("hi\n", output.ToString());
    }

    [Fact]
    public void Over_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => StreamTerminalSource.Over(new StreamPair(new StringWriter(), new StringWriter()), null!));

    [Fact]
    public void Open_FailsWhenTheFactoryCreatesNoSink() =>
        Assert.ThrowsAny<InvalidOperationException>(() =>
            StreamTerminalSource.Over(new StreamPair(new StringWriter(), new StringWriter()), new NullFactory()).Open());
}
