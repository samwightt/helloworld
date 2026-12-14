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

        Assert.ThrowsAny<InvalidOperationException>(() => channel.Send(1));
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

    [Theory]
    [InlineData("a\u001bb", "U+001B (escape) at position 2")]
    [InlineData("\u202e", "U+202E (right-to-left override) at position 1")]
    public void Format_RefusesUnprintableTextAndSaysWhatAndWhere(string text, string expected)
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTextFormatter<int>.Over(new FixedFormatter(text)).Format(1));

        Assert.Contains(expected, failure.Message);
        Assert.Contains("one printable line", failure.Message);
    }

    [Fact]
    public void Format_OfNoText_NamesTheFormatterAndSaysItReturnedNothingItself()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTextFormatter<int>.Over(new FixedFormatter(null)).Format(1));

        Assert.Contains("The formatter FixedFormatter returned no text. It returned nothing itself.", failure.Message);
    }

    [Fact]
    public void Format_QuotesHowTheOffendingTextStarts()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTextFormatter<int>.Over(new FixedFormatter("Hello\u001b[31m")).Format(1));

        Assert.Contains("The text starts \"Hello", failure.Message);
    }

    [Fact]
    public void Format_SaysEveryKindOfProblemAtOnce()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedTextFormatter<int>.Over(new FixedFormatter("a\nb\u001b")).Format(1));

        Assert.Contains("a line feed at position 2 and also U+001B (escape) at position 4", failure.Message);
    }

    [Fact]
    public void Format_AcceptsNonAsciiPrintableText() =>
        Assert.Equal("¡Hola, 世界!", CheckedTextFormatter<int>.Over(new FixedFormatter("¡Hola, 世界!")).Format(1));

    [Fact]
    public void Format_RefusesALineBreakThroughTheStandardStack()
    {
        var stacked = Halcyon.Output.Formatting.Stacking.FormatterStack.Safe<int>(new FixedFormatter("x\ny"));

        Assert.Throws<InvalidOperationException>(() => stacked.Format(1));
    }

    private sealed class ByValue : ITextFormatter<int>
    {
        public string Format(int value) => value switch { 1 => "fine", 2 => null!, _ => "bad\u0007" };
    }

    [Fact]
    public void Format_SaysWhichRequestWasRejectedWhetherEmptyOrUnprintable()
    {
        var formatter = CheckedTextFormatter<int>.Over(new ByValue());
        formatter.Format(1);

        var empty = Assert.Throws<InvalidOperationException>(() => formatter.Format(2));
        var unprintable = Assert.Throws<InvalidOperationException>(() => formatter.Format(3));

        Assert.EndsWith("(request 2)", empty.Message);
        Assert.EndsWith("(request 3, after 1 earlier failure)", unprintable.Message);
    }
}
