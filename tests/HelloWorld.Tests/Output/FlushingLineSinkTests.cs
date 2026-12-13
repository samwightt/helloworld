using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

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
    public void SynchronizedLineSink_Over_FlushesTheWriterItWritesTo()
    {
        var writer = new FlushCountingWriter();

        SynchronizedLineSink.Over(writer).WriteLine("hi");

        Assert.Equal(1, writer.Flushes);
    }
}
