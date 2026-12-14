using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks;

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

    [Fact]
    public void From_ExposesThePairingsHalvesByReference()
    {
        var output = TextWriterLineSink.Over(new StringWriter());
        var error = TextWriterLineSink.Over(new StringWriter());

        var pair = LineSinkPair.From(new OutputErrorPair<ILineSink>(output, error));

        Assert.Same(output, pair.Output);
        Assert.Same(error, pair.Error);
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LineSinkPair.From(null!));

    [Fact]
    public void Pairs_BuiltEitherWayAreEqual()
    {
        var output = TextWriterLineSink.Over(new StringWriter());
        var error = TextWriterLineSink.Over(new StringWriter());

        Assert.Equal(new LineSinkPair(output, error), LineSinkPair.From(new OutputErrorPair<ILineSink>(output, error)));
    }

    [Fact]
    public void Create_OverOneSharedWriter_UsesOneSinkForBothSides()
    {
        var shared = new StringWriter();

        var pair = LineSinkPair.Create(shared, shared, SynchronizedLineSinkFactory.Instance);
        pair.Output.WriteLine("out");
        pair.Error.WriteLine("err");

        Assert.Same(pair.Output, pair.Error);
        Assert.Equal($"out{Environment.NewLine}err{Environment.NewLine}", shared.ToString());
    }

    [Fact]
    public void Create_OverTwoWriters_KeepsTheSidesSeparateAndTheErrorSinkLazy()
    {
        var created = new List<TextWriter>();
        var output = new StringWriter();
        var error = new StringWriter();

        var pair = LineSinkPair.Create(output, error, new RecordingFactory(created));

        Assert.NotSame(pair.Output, pair.Error);
        Assert.Equal([output], created);
        pair.Error.WriteLine("boom");
        Assert.Equal([output, error], created);
        Assert.Equal($"boom{Environment.NewLine}", error.ToString());
    }

    private sealed class RecordingFactory(List<TextWriter> created) : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer)
        {
            created.Add(writer);
            return SynchronizedLineSinkFactory.Instance.Create(writer);
        }
    }

    [Fact]
    public void NullArguments_AreNamed()
    {
        var halves = Assert.Throws<ArgumentNullException>(() => LineSinkPair.From(null!));
        var streams = Assert.Throws<ArgumentNullException>(() => LineSinkPair.Create((Halcyon.Output.Terminals.Streams.StreamPair)null!, Halcyon.Output.Sinks.Factories.SynchronizedLineSinkFactory.Instance));

        Assert.Contains("missing pair of halves", halves.Message);
        Assert.Contains("no streams to make a pair of line sinks over", streams.Message);
    }
}
