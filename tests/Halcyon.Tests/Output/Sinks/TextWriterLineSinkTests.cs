using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;

namespace Halcyon.Tests.Output.Sinks;

public class TextWriterLineSinkTests
{
    [Fact]
    public void WriteLine_AppendsTheLineToTheWriter()
    {
        var output = new StringWriter { NewLine = "\n" };
        var sink = new TextWriterLineSink(output);

        sink.WriteLine("one");
        sink.WriteLine("two");

        Assert.Equal("one\ntwo\n", output.ToString());
    }

    [Fact]
    public void WriteLine_RejectsNullLine() =>
        Assert.Throws<ArgumentNullException>(() => new TextWriterLineSink(new StringWriter()).WriteLine(null!));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new TextWriterLineSink(null!));

    [Fact]
    public void Over_AppendsLinesToTheGivenWriter()
    {
        var writer = new StringWriter { NewLine = "\n" };

        var sink = TextWriterLineSink.Over(writer);
        sink.WriteLine("one");
        sink.WriteLine("two");

        Assert.Equal("one\ntwo\n", writer.ToString());
    }

    [Fact]
    public void Over_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => TextWriterLineSink.Over(null!));

    private sealed class FlushCounter : StringWriter
    {
        public int Flushes { get; private set; }

        public override void Flush()
        {
            Flushes++;
            base.Flush();
        }
    }

    [Fact]
    public void FlushingOver_WritesTheLineThenFlushesTheSameWriter()
    {
        var output = new FlushCounter { NewLine = "\n" };

        FlushingLineSink.Over(TextWriterLineSink.Over(output), output).WriteLine("one");

        Assert.Equal("one\n", output.ToString());
        Assert.Equal(1, output.Flushes);
    }
}
