using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Stacking;

namespace Halcyon.Tests.Output.Sinks.Decorators;

public class SingleLineSinkTests
{
    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    [Fact]
    public void WriteLine_PassesASingleLineThrough()
    {
        var inner = new RecordingSink();

        SingleLineSink.Over(inner).WriteLine("Hello, World!");

        Assert.Equal(["Hello, World!"], inner.Lines);
    }

    [Fact]
    public void WriteLine_PassesAnEmptyLineThrough()
    {
        var inner = new RecordingSink();

        SingleLineSink.Over(inner).WriteLine(string.Empty);

        Assert.Equal([string.Empty], inner.Lines);
    }

    [Theory]
    [InlineData("a\nb", "a line feed", 2)]
    [InlineData("ab\r", "a carriage return", 3)]
    [InlineData("\r\n", "a carriage return", 1)]
    public void WriteLine_RefusesALineBreakAndNamesIt(string line, string kind, int position)
    {
        var inner = new RecordingSink();

        var failure = Assert.Throws<ArgumentException>(() => SingleLineSink.Over(inner).WriteLine(line));

        Assert.Contains(kind, failure.Message);
        Assert.Contains($"position {position}", failure.Message);
        Assert.Empty(inner.Lines);
    }

    [Fact]
    public void WriteLine_RejectsNullAndOver_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => SingleLineSink.Over(new RecordingSink()).WriteLine(null!));
        Assert.Throws<ArgumentNullException>(() => SingleLineSink.Over(null!));
    }

    [Fact]
    public void TheStandardStack_WritesAnOrdinaryLineAndRefusesOneWithABreak()
    {
        var writer = new StringWriter();
        var sink = LineSinkStack.For(writer);

        sink.WriteLine("one");
        Assert.Throws<ArgumentException>(() => sink.WriteLine("two\nthree"));

        Assert.Equal("one" + writer.NewLine, writer.ToString());
    }

    [Fact]
    public void TheSingleLineLayer_WrapsInASingleLineSinkAndRejectsANullWriter()
    {
        Assert.IsType<SingleLineSink>(LineSinkLayers.SingleLine.Wrap(new RecordingSink(), new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => LineSinkLayers.SingleLine.Wrap(new RecordingSink(), null!));
    }
}
