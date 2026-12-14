using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Tests.Output.Sinks.Decorators;

public class FlushingLineSinkTests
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

    private sealed class FailingSink : ILineSink
    {
        public void WriteLine(string line) => throw new IOException("closed");
    }

    [Fact]
    public void WriteLine_WritesTheLineThenFlushes()
    {
        var writer = new FlushCountingWriter { NewLine = "\n" };

        FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer).WriteLine("hi");

        Assert.Equal("hi\n", writer.ToString());
        Assert.Equal(1, writer.Flushes);
    }

    [Fact]
    public void WriteLine_FlushesAfterEveryLine()
    {
        var writer = new FlushCountingWriter();
        var sink = FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer);

        sink.WriteLine("a");
        sink.WriteLine("b");

        Assert.Equal(2, writer.Flushes);
    }

    [Fact]
    public void WriteLine_DoesNotFlushWhenTheWriteFails()
    {
        var writer = new FlushCountingWriter();

        Assert.Throws<IOException>(() => FlushingLineSink.Over(new FailingSink(), writer).WriteLine("x"));
        Assert.Equal(0, writer.Flushes);
    }

    [Fact]
    public void WriteLine_RejectsNullLineWithoutFlushing()
    {
        var writer = new FlushCountingWriter();

        Assert.Throws<ArgumentNullException>(() => FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer).WriteLine(null!));
        Assert.Equal(0, writer.Flushes);
    }

    [Fact]
    public void Over_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => FlushingLineSink.Over(null!, new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => FlushingLineSink.Over(new FailingSink(), null!));
    }

    [Fact]
    public void SynchronizedOver_WritesAndFlushesThroughTheFlushingSink()
    {
        var output = new FlushCountingWriter { NewLine = "\n" };

        SynchronizedLineSink.Over(FlushingLineSink.Over(TextWriterLineSink.Over(output), output)).WriteLine("one");

        Assert.Equal("one\n", output.ToString());
        Assert.Equal(1, output.Flushes);
    }

    [Fact]
    public void SynchronizedOver_PropagatesFailuresOfTheInnerSink() =>
        Assert.Throws<IOException>(() =>
            SynchronizedLineSink.Over(FlushingLineSink.Over(new FailingSink(), new StringWriter())).WriteLine("x"));

    private sealed class FlushRefusingWriter(Exception failure) : StringWriter
    {
        public override void Flush() => throw failure;
    }

    [Fact]
    public void WriteLine_SaysTheLineWasWrittenButNotFlushedWhenFlushingFails()
    {
        var cause = new IOException("disk full");
        var writer = new FlushRefusingWriter(cause) { NewLine = "\n" };

        var failure = Assert.Throws<LineWriteException>(() => FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer).WriteLine("hi"));

        Assert.Equal("Wrote but could not flush a line of 2 characters (\"hi\") to a FlushRefusingWriter: disk full", failure.Message);
        Assert.Same(cause, failure.InnerException);
        Assert.Equal("hi\n", writer.ToString());
    }

    [Fact]
    public void WriteLine_DoesNotWrapAFlushFailureItDoesNotExplain() =>
        Assert.Throws<InvalidOperationException>(() =>
        {
            var writer = new FlushRefusingWriter(new InvalidOperationException("w"));
            FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer).WriteLine("hi");
        });

    private sealed class FlushFailsOnSecond : StringWriter
    {
        private int _flushes;

        public override void Flush()
        {
            if (++_flushes > 1)
            {
                throw new IOException("disk full");
            }
        }
    }

    [Fact]
    public void Write_ReportsTheEarlierFlushedLinesWhenAFlushFails()
    {
        var writer = new FlushFailsOnSecond();
        var sink = FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer);
        sink.WriteLine("a");

        var failure = Assert.Throws<LineWriteException>(() => sink.WriteLine("b"));

        Assert.Equal(1, failure.EarlierLines);
        Assert.Contains("Wrote but could not flush", failure.Message);
        Assert.Contains("(it had written 1 line without trouble)", failure.Message);
    }

    [Fact]
    public void Write_CountsFlushFailuresToo()
    {
        var writer = new FlushRefusingWriter(new IOException("x"));
        var sink = FlushingLineSink.Over(TextWriterLineSink.Over(writer), writer);

        Assert.Throws<LineWriteException>(() => sink.WriteLine("a"));
        var second = Assert.Throws<LineWriteException>(() => sink.WriteLine("b"));

        Assert.Equal(1, second.EarlierFailures);
        Assert.Contains("[failure 2 of this sink]", second.Message);
    }
}
