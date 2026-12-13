using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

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
        Assert.IsType<SynchronizedLineSink>(terminal.Error);
        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void Over_WritesLinesToTheWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };

        SynchronizedLineSink.Over(writer).WriteLine("hello");

        Assert.Equal("hello\n", writer.ToString());
    }

    [Fact]
    public void Over_SerialisesConcurrentWritesToTheWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };
        var sink = SynchronizedLineSink.Over(writer);

        Parallel.For(0, 200, _ => sink.WriteLine("0123456789"));

        var lines = writer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(200, lines.Length);
        Assert.All(lines, line => Assert.Equal("0123456789", line));
    }

    [Fact]
    public void Over_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedLineSink.Over(null!));
}
