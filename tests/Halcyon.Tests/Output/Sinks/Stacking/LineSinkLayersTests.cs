using Halcyon.Output.Sinks.Stacking;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Sinks;

public class LineSinkLayersTests
{
    private sealed class FlushCounter : StringWriter
    {
        public int Flushes { get; private set; }

        public override void Flush()
        {
            Flushes++;
            base.Flush();
        }
    }

    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void Flushing_FlushesTheWriterAfterEachLine()
    {
        var writer = new FlushCounter { NewLine = "\n" };
        var sink = LineSinkLayers.Flushing.Wrap(TextWriterLineSink.Over(writer), writer);

        sink.WriteLine("one");
        sink.WriteLine("two");

        Assert.Equal("one\ntwo\n", writer.ToString());
        Assert.Equal(2, writer.Flushes);
    }

    [Fact]
    public void Synchronized_DeliversEveryLineFromConcurrentWriters()
    {
        var inner = new RecordingSink();
        var sink = LineSinkLayers.Synchronized.Wrap(inner, new StringWriter());

        Parallel.For(0, 200, i => sink.WriteLine(i.ToString()));

        Assert.Equal(200, inner.Lines.Count);
        Assert.Equal(200, inner.Lines.Distinct().Count());
    }

    [Fact]
    public void Layers_RejectNullArguments()
    {
        var writer = new StringWriter();
        var inner = new RecordingSink();

        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.Flushing.Wrap(null!, writer));
        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.Flushing.Wrap(inner, null!));
        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.Synchronized.Wrap(null!, writer));
        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.Synchronized.Wrap(inner, null!));
    }

    [Fact]
    public void Stack_FlushesInsideTheLock()
    {
        var writer = new FlushCounter { NewLine = "\n" };

        var sink = LineSinkStack.For(writer);
        Parallel.For(0, 100, i => sink.WriteLine("x"));

        Assert.Equal(100, writer.Flushes);
        Assert.Equal(100, writer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
    }

    private sealed class WritesBackIntoItself : ILineSink
    {
        public ILineSink? Outer { get; set; }

        public void WriteLine(string line) => Outer!.WriteLine(line);
    }

    [Fact]
    public void NonReentrant_PassesLinesThroughInOrder()
    {
        var inner = new RecordingSink();
        var sink = LineSinkLayers.NonReentrant.Wrap(inner, new StringWriter());

        sink.WriteLine("a");
        sink.WriteLine("b");

        Assert.Equal(["a", "b"], inner.Lines);
    }

    [Fact]
    public void NonReentrant_RefusesAWriteStartedFromInsideAWriteAndNamesTheSink()
    {
        var inner = new WritesBackIntoItself();
        var sink = LineSinkLayers.NonReentrant.Wrap(inner, new StringWriter());
        inner.Outer = sink;

        var failure = Assert.Throws<InvalidOperationException>(() => sink.WriteLine("loop"));

        Assert.Equal("The line sink was asked to write while it was already writing a line. [WritesBackIntoItself] It called back into the stack itself. It is being re-entered on the thread that is already running it.", failure.Message);
    }

    [Fact]
    public void NonReentrant_WorksAgainAfterAFailedWrite()
    {
        var inner = new WritesBackIntoItself();
        var sink = LineSinkLayers.NonReentrant.Wrap(inner, new StringWriter());
        inner.Outer = sink;
        Assert.Throws<InvalidOperationException>(() => sink.WriteLine("loop"));
        var recording = new RecordingSink();

        Assert.Equal(["ok"], WriteOnce(LineSinkLayers.NonReentrant.Wrap(recording, new StringWriter()), recording));
        Assert.Throws<InvalidOperationException>(() => sink.WriteLine("loop again"));
    }

    private static List<string> WriteOnce(ILineSink sink, RecordingSink recording)
    {
        sink.WriteLine("ok");
        return recording.Lines;
    }

    [Fact]
    public void NonReentrant_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.NonReentrant.Wrap(null!, new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.NonReentrant.Wrap(new RecordingSink(), null!));
    }

    [Fact]
    public void Layers_NameThemselvesWhenAPartIsMissing()
    {
        var inner = new StringWriter();
        var flushing = Assert.Throws<ArgumentNullException>(() => LineSinkLayers.NonReentrant.Wrap(null!, inner));
        var synchronized = Assert.Throws<ArgumentNullException>(() => LineSinkLayers.Synchronized.Wrap(new TextWriterLineSink(inner), null!));
        var nonReentrant = Assert.Throws<ArgumentNullException>(() => LineSinkLayers.NonReentrant.Wrap(new TextWriterLineSink(inner), null!));

        Assert.Contains("NonReentrantLayer has no sink to wrap.", flushing.Message);
        Assert.Contains("cannot wrap a sink without the writer it writes to.", synchronized.Message);
        Assert.Contains("cannot wrap a sink without the writer it writes to.", nonReentrant.Message);
    }
}
