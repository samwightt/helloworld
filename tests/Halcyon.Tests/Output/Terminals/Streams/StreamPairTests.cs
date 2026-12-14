using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Factories;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Tests.Output.Terminals.Streams;

[Collection("Console")]
public class StreamPairTests
{
    [Fact]
    public void Constructor_ExposesBothStreams()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var pair = new StreamPair(output, error);

        Assert.Same(output, pair.Output);
        Assert.Same(error, pair.Error);
    }

    [Fact]
    public void Constructor_RejectsNullStreams()
    {
        Assert.Throws<ArgumentNullException>(() => new StreamPair(null!, new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => new StreamPair(new StringWriter(), null!));
    }

    [Fact]
    public void ToTerminal_RoutesOutputAndErrorToTheirOwnStreams()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var terminal = new StreamPair(output, error).ToTerminal();
        terminal.Output.WriteLine("out");
        terminal.Error.WriteLine("err");

        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void Standard_CapturesTheCurrentConsoleStreams()
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter();
        var error = new StringWriter();
        try
        {
            Console.SetOut(output);
            Console.SetError(error);

            var pair = StreamPair.Standard();

            Assert.Same(Console.Out, pair.Output);
            Assert.Same(Console.Error, pair.Error);
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    private sealed class CountingFactory : ILineSinkFactory
    {
        public int Created { get; private set; }

        public ILineSink Create(TextWriter writer)
        {
            Created++;
            return TextWriterLineSink.Over(writer);
        }
    }

    [Fact]
    public void ToTerminal_WithAFactoryBuildsBothSinksThroughIt()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        var factory = new CountingFactory();

        var terminal = new StreamPair(output, error).ToTerminal(factory);
        terminal.Output.WriteLine("out");
        terminal.Error.WriteLine("err");

        Assert.Equal(2, factory.Created);
        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void ToTerminal_WithANullFactoryIsRejected() =>
        Assert.Throws<ArgumentNullException>(() => new StreamPair(new StringWriter(), new StringWriter()).ToTerminal(null!));

    [Fact]
    public void ToSinks_WrapsEachStreamInItsOwnSink()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var sinks = new StreamPair(output, error).ToSinks(SynchronizedLineSinkFactory.Instance);
        sinks.Output.WriteLine("o");
        sinks.Error.WriteLine("e");

        Assert.Equal("o\n", output.ToString());
        Assert.Equal("e\n", error.ToString());
    }

    [Fact]
    public void ToSinks_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => new StreamPair(new StringWriter(), new StringWriter()).ToSinks(null!));

    [Fact]
    public void ToSinks_WithoutAFactoryWrapsEachStreamInItsOwnSerialisedSink()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var sinks = new StreamPair(output, error).ToSinks();
        sinks.Output.WriteLine("o");
        sinks.Error.WriteLine("e");

        Assert.Equal("o\n", output.ToString());
        Assert.Equal("e\n", error.ToString());
        Assert.IsType<SynchronizedLineSink>(sinks.Output);
        Assert.IsType<LazyLineSink>(sinks.Error);
    }

    [Fact]
    public void Half_PicksTheStreamForTheSide()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var pair = new StreamPair(output, error);

        Assert.Same(output, pair.Half(StreamSide.Output));
        Assert.Same(error, pair.Half(StreamSide.Error));
    }

    [Fact]
    public void IsOneStream_IsTrueOnlyWhenBothSidesAreTheSameWriter()
    {
        var shared = new StringWriter();

        Assert.True(new StreamPair(shared, shared).IsOneStream);
        Assert.False(new StreamPair(new StringWriter(), new StringWriter()).IsOneStream);
    }
}
