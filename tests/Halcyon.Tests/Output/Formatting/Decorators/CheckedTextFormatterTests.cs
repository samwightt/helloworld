using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting.Channels;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Formatting.Decorators;

public class CheckedTextFormatterTests
{
    private sealed class FixedFormatter(string? text) : ITextFormatter<int>
    {
        public string Format(int value) => text!;
    }

    [Fact]
    public void Format_PassesTheWrappedTextThrough() =>
        Assert.Equal("text", CheckedTextFormatter<int>.Over(new FixedFormatter("text")).Format(1));

    [Fact]
    public void Format_AllowsEmptyText() =>
        Assert.Equal("", CheckedTextFormatter<int>.Over(new FixedFormatter("")).Format(1));

    [Fact]
    public void Format_FailsClearlyWhenTheWrappedFormatterReturnsNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTextFormatter<int>.Over(new FixedFormatter(null)).Format(1));

        Assert.Contains("no text", failure.Message);
    }

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedTextFormatter<int>.Over(null!));

    [Fact]
    public void Channel_FailsBeforeWritingWhenItsFormatterReturnsNothing()
    {
        var output = new StringWriter();
        var channel = new FormattedLineChannel<int>(TextWriterLineSink.Over(output), new FixedFormatter(null));

        Assert.Throws<InvalidOperationException>(() => channel.Send(1));
        Assert.Equal("", output.ToString());
    }

    [Theory]
    [InlineData("ab\ncd", 3)]
    [InlineData("a\r", 2)]
    [InlineData("\n", 1)]
    public void Format_RefusesTextWithALineBreakAndNamesTheFormatterAndPosition(string text, int position)
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTextFormatter<int>.Over(new FixedFormatter(text)).Format(1));

        Assert.Contains("FixedFormatter", failure.Message);
        Assert.Contains($"at position {position}", failure.Message);
    }

    [Fact]
    public void Format_RefusesALineBreakThroughTheStandardStack()
    {
        var stacked = Halcyon.Output.Formatting.Stacking.FormatterStack.Safe<int>(new FixedFormatter("x\ny"));

        Assert.Throws<InvalidOperationException>(() => stacked.Format(1));
    }
}
