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

    private sealed class FailingWriter(Exception failure) : StringWriter
    {
        public override void WriteLine(string? value) => throw failure;
    }

    [Fact]
    public void WriteLine_UsesTheWritersOwnLineTerminator()
    {
        var output = new StringWriter { NewLine = "\r\n" };

        new TextWriterLineSink(output).WriteLine("one");

        Assert.Equal("one\r\n", output.ToString());
    }

    [Fact]
    public void WriteLine_WritesAnEmptyLineAsJustATerminator()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextWriterLineSink(output).WriteLine("");

        Assert.Equal("\n", output.ToString());
    }

    [Fact]
    public void WriteLine_NamesTheLineAndTheWriterWhenTheWriterFailsWithAnIOException()
    {
        var cause = new IOException("The pipe is being closed.");

        var failure = Assert.Throws<LineWriteException>(() => new TextWriterLineSink(new FailingWriter(cause)).WriteLine("Hello, World!"));

        Assert.Equal("Could not write a line of 13 characters (\"Hello, World!\") to a FailingWriter: The pipe is being closed.", failure.Message);
        Assert.Equal(13, failure.LineLength);
        Assert.Same(cause, failure.InnerException);
    }

    [Fact]
    public void WriteLine_QuotesOnlyTheStartOfALongLine()
    {
        var failure = Assert.Throws<LineWriteException>(() => new TextWriterLineSink(new FailingWriter(new IOException("no"))).WriteLine(new string('x', 100)));

        Assert.Contains($"({'"'}{new string('x', 39)}…{'"'})", failure.Message);
        Assert.Contains("100 characters", failure.Message);
    }

    [Fact]
    public void WriteLine_NeverSplitsAnEmojiWhenQuotingALongLine()
    {
        var line = string.Concat(Enumerable.Repeat("\U0001F600", 60));

        var failure = Assert.Throws<LineWriteException>(() => new TextWriterLineSink(new FailingWriter(new IOException("no"))).WriteLine(line));

        Assert.Contains($"({'"'}{string.Concat(Enumerable.Repeat("\U0001F600", 39))}…{'"'})", failure.Message);
        Assert.DoesNotContain("\uFFFD", failure.Message);
    }

    [Fact]
    public void WriteLine_QuotesAShortEmojiLineWhole()
    {
        var line = string.Concat(Enumerable.Repeat("\U0001F600", 40));

        var failure = Assert.Throws<LineWriteException>(() => new TextWriterLineSink(new FailingWriter(new IOException("no"))).WriteLine(line));

        Assert.Contains($"({'"'}{line}{'"'})", failure.Message);
    }

    [Fact]
    public void WriteLine_DoesNotWrapOtherFailures() =>
        Assert.Throws<InvalidOperationException>(() => new TextWriterLineSink(new FailingWriter(new InvalidOperationException("writer"))).WriteLine("x"));

    [Fact]
    public void LineWriteException_IsAnIOExceptionAndRefusesNulls()
    {
        Assert.IsAssignableFrom<IOException>(new LineWriteException("x", new StringWriter(), new IOException("no")));
        Assert.Throws<ArgumentNullException>(() => new LineWriteException(null!, new StringWriter(), new IOException()));
        Assert.Throws<ArgumentNullException>(() => new LineWriteException("x", null!, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new LineWriteException("x", new StringWriter(), null!));
    }

    [Fact]
    public void WhileFlushing_KeepsTheLineLengthAndRefusesNulls()
    {
        var failure = LineWriteException.WhileFlushing("abc", new StringWriter(), new IOException("no"));

        Assert.Equal(3, failure.LineLength);
        Assert.StartsWith("Wrote but could not flush a line of 3 characters", failure.Message);
        Assert.Throws<ArgumentNullException>(() => LineWriteException.WhileFlushing(null!, new StringWriter(), new IOException()));
    }
}
