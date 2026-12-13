using Halcyon.Output.Formatting.Channels;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Formatting.Channels;

public class FormattedLineTests
{
    private sealed class Sink(List<string> lines) : ILineSink
    {
        public void WriteLine(string line) => lines.Add(line);
    }

    private sealed class UpperFormatter : ITextFormatter<string>
    {
        public string Format(string value) => value.ToUpperInvariant();
    }

    [Fact]
    public void Of_KeepsTheText() => Assert.Equal("hi", FormattedLine.Of("hi").Text);

    [Fact]
    public void Of_RejectsNull() => Assert.Throws<ArgumentNullException>(() => FormattedLine.Of(null!));

    [Fact]
    public void WriteTo_WritesTheTextAsOneLine()
    {
        var lines = new List<string>();

        FormattedLine.Of("hi").WriteTo(new Sink(lines));

        Assert.Equal(["hi"], lines);
    }

    [Fact]
    public void WriteTo_RejectsANullSink() =>
        Assert.Throws<ArgumentNullException>(() => FormattedLine.Of("hi").WriteTo(null!));

    [Fact]
    public void ToString_IsTheText() => Assert.Equal("hi", FormattedLine.Of("hi").ToString());

    [Fact]
    public void Channel_Format_ProducesTheFormattedLineWithoutWritingIt()
    {
        var lines = new List<string>();
        var channel = FormattedLineChannel<string>.Over(new Sink(lines), new UpperFormatter());

        var line = channel.Format("hi");

        Assert.Equal("HI", line.Text);
        Assert.Empty(lines);
    }

    [Fact]
    public void Channel_Format_RejectsANullValue()
    {
        var channel = FormattedLineChannel<string>.Over(new Sink([]), new UpperFormatter());

        Assert.Throws<ArgumentNullException>(() => channel.Format(null!));
    }
}
