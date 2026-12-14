using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Stacking;
using Halcyon.Output.Sinks.Decorators.Validation;

namespace Halcyon.Tests.Output.Sinks.Decorators.Validation;

public class PrintableLineSinkTests
{
    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Theory]
    [InlineData("Hello, World!")]
    [InlineData("¡Hola, Mundo! 世界 ☺")]
    [InlineData("")]
    public void WriteLine_PassesPrintableTextOn(string line)
    {
        var inner = new RecordingSink();

        PrintableLineSink.Over(inner).WriteLine(line);

        Assert.Equal([line], inner.Lines);
    }

    [Theory]
    [InlineData("\u001b[31mred", "U+001B (escape) at position 1")]
    [InlineData("a‮b", "U+202E (right-to-left override) at position 2")]
    public void WriteLine_RefusesUnprintableTextWithoutWritingIt(string line, string expected)
    {
        var inner = new RecordingSink();

        var failure = Assert.Throws<LineRejectedException>(() => PrintableLineSink.Over(inner).WriteLine(line));

        Assert.Contains(expected, failure.Message);
        Assert.Empty(inner.Lines);
    }

    [Fact]
    public void WriteLine_RefusesNullAndOver_RefusesANullSink()
    {
        Assert.Throws<ArgumentNullException>(() => PrintableLineSink.Over(new RecordingSink()).WriteLine(null!));
        Assert.Throws<ArgumentNullException>(() => PrintableLineSink.Over(null!));
    }

    [Fact]
    public void TheStandardStackRefusesAnEscapeSequenceBeforeItReachesTheWriter()
    {
        var writer = new StringWriter();

        Assert.Throws<LineRejectedException>(() => LineSinkStack.For(writer).WriteLine("\u001b[2J"));

        Assert.Equal(string.Empty, writer.ToString());
    }

    [Fact]
    public void TheStandardStackStillWritesOrdinaryLines()
    {
        var writer = new StringWriter();

        LineSinkStack.For(writer).WriteLine("Hello, World!");

        Assert.Equal("Hello, World!" + writer.NewLine, writer.ToString());
    }

    [Fact]
    public void ARefusal_NamesThePrintableSinkAndHowManyLinesItHadJudged()
    {
        var sink = PrintableLineSink.Over(new StringWriterSink());

        sink.WriteLine("ok");
        var failure = Assert.Throws<LineRejectedException>(() => sink.WriteLine("a\u001b[0m"));

        Assert.Contains("PrintableLineSink refused a line of 5 characters", failure.Message);
        Assert.Contains("(request 2)", failure.Message);
    }

    private sealed class StringWriterSink : ILineSink
    {
        public void WriteLine(string line)
        {
        }
    }
}
