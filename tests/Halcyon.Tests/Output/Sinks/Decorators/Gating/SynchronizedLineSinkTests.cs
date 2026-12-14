using Halcyon.Output.Sinks.Stacking;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Tests.Output.Sinks.Decorators.Gating;

public class SynchronizedLineSinkTests
{
    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    /// <summary>Detects overlapping calls: each write enters, yields, then leaves.</summary>
    private sealed class OverlapDetectingSink : ILineSink
    {
        private int _active;

        public int MaxActive { get; private set; }

        public void WriteLine(string line)
        {
            var now = Interlocked.Increment(ref _active);
            MaxActive = Math.Max(MaxActive, now);
            Thread.Sleep(1);
            Interlocked.Decrement(ref _active);
        }
    }

    [Fact]
    public void WriteLine_ForwardsTheLineToTheInnerSink()
    {
        var inner = new RecordingSink();

        new SynchronizedLineSink(inner).WriteLine("hello");

        Assert.Equal(["hello"], inner.Lines);
    }

    [Fact]
    public void WriteLine_NeverLetsTwoWritesOverlap()
    {
        var inner = new OverlapDetectingSink();
        var sink = new SynchronizedLineSink(inner);

        Parallel.For(0, 40, _ => sink.WriteLine("x"));

        Assert.Equal(1, inner.MaxActive);
    }

    [Fact]
    public void WriteLine_RejectsNullLineWithoutForwarding()
    {
        var inner = new RecordingSink();

        Assert.Throws<ArgumentNullException>(() => new SynchronizedLineSink(inner).WriteLine(null!));
        Assert.Empty(inner.Lines);
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new SynchronizedLineSink(null!));

    [Fact]
    public void Terminal_Over_WrapsItsSinksSoLinesStillReachTheirWriters()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var terminal = Terminal.Over(output, error);
        terminal.Output.WriteLine("out");
        terminal.Error.WriteLine("err");

        Assert.IsType<SynchronizedLineSink>(terminal.Output);
        Assert.IsType<LazyLineSink>(terminal.Error);
        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void Over_WritesLinesThroughToTheWrappedSink()
    {
        var sink = new RecordingSink();

        SynchronizedLineSink.Over(sink).WriteLine("hello");

        Assert.Equal(["hello"], sink.Lines);
    }

    [Fact]
    public void Over_RejectsANullSink() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedLineSink.Over(null!));

    [Fact]
    public void LineSinkStack_BuildsItsOuterLayerWithTheSynchronisedSink()
    {
        Assert.IsType<SynchronizedLineSink>(LineSinkStack.For(new StringWriter()));
    }
}
