using Halcyon.Output.Sinks.Stacking;
using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Factories;

using Halcyon.Domain.Patterns.Layering;
using Halcyon.Output.Sinks.Decorators.Gating;
namespace Halcyon.Tests.Output.Sinks;

public class LineSinkStackTests
{
    private sealed class FlushCountingWriter : StringWriter
    {
        public int Flushes { get; private set; }

        public override void Flush()
        {
            Flushes++;
            base.Flush();
        }
    }

    [Fact]
    public void For_WritesLinesToTheWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };

        LineSinkStack.For(writer).WriteLine("hello");

        Assert.Equal("hello\n", writer.ToString());
    }

    [Fact]
    public void For_FlushesTheWriterAfterEachLine()
    {
        var writer = new FlushCountingWriter();
        var sink = LineSinkStack.For(writer);

        sink.WriteLine("a");
        sink.WriteLine("b");

        Assert.Equal(2, writer.Flushes);
    }

    [Fact]
    public void For_SerialisesConcurrentWritesToTheWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };
        var sink = LineSinkStack.For(writer);

        Parallel.For(0, 200, _ => sink.WriteLine("0123456789"));

        var lines = writer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(200, lines.Length);
        Assert.All(lines, line => Assert.Equal("0123456789", line));
    }

    [Fact]
    public void For_ReturnsTheSynchronizedOuterLayer() =>
        Assert.IsType<SynchronizedLineSink>(LineSinkStack.For(new StringWriter()));

    [Fact]
    public void For_RefusesAWriterThatWritesBackThroughTheSameStack()
    {
        var writer = new ReentrantWriter();
        var sink = LineSinkStack.For(writer);
        writer.Sink = sink;

        var failure = Assert.Throws<InvalidOperationException>(() => sink.WriteLine("loop"));

        Assert.Contains("already writing a line", failure.Message);
    }

    private sealed class ReentrantWriter : StringWriter
    {
        public ILineSink? Sink { get; set; }

        public override void WriteLine(string? value) => Sink!.WriteLine(value!);
    }

    [Fact]
    public void For_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => LineSinkStack.For(null!));

    [Fact]
    public void Factory_CreatesTheStack()
    {
        var writer = new FlushCountingWriter();

        SynchronizedLineSinkFactory.Instance.Create(writer).WriteLine("x");

        Assert.Equal(1, writer.Flushes);
    }

    private sealed class RefusingLayer : ILineSinkLayer
    {
        public ILineSink Wrap(ILineSink inner, TextWriter writer) => null!;
    }

    [Fact]
    public void For_WithALayerThatReturnsNoSink_FailsNamingTheLayer()
    {
        var layers = Halcyon.Domain.Patterns.Layering.Chain<ILineSinkLayer>.Of([new RefusingLayer()]);

        var error = Assert.Throws<InvalidOperationException>(() => LineSinkStack.For(new StringWriter(), layers));

        Assert.Equal("Layer 1 of 1 (RefusingLayer) returned nothing. Stack: RefusingLayer.", error.Message);
    }

    [Fact]
    public void For_WithNoLayers_WritesStraightToTheWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };

        LineSinkStack.For(writer, Halcyon.Domain.Patterns.Layering.Chain<ILineSinkLayer>.Of([])).WriteLine("x");

        Assert.Equal("x\n", writer.ToString());
    }

    [Fact]
    public void For_RejectsNullLayers() =>
        Assert.Throws<ArgumentNullException>(() => LineSinkStack.For(new StringWriter(), null!));
}
