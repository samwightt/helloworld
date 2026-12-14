using Halcyon.Output.Failures;
using Halcyon.Output.Formatting.Channels;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Formatting.Channels;

public class FormattingFailureTests
{
    private sealed class Failing(Exception failure) : ITextFormatter<string>
    {
        public string Format(string value) => throw failure;
    }

    private sealed class Echo : ITextFormatter<string>
    {
        public string Format(string value) => value;
    }

    private static FormattedLineChannel<string> ChannelOver(ITextFormatter<string> formatter, StringWriter output) =>
        FormattedLineChannel<string>.Over(TextWriterLineSink.Over(output), formatter);

    [Fact]
    public void Format_NamesTheFormatterAndTheValueType()
    {
        var cause = new FormatException("bad");

        var failure = Assert.Throws<FormattingException>(() => ChannelOver(new Failing(cause), new StringWriter()).Send("x"));

        Assert.Equal("Failing", failure.FormatterName);
        Assert.Equal("Could not format a String with Failing", failure.Message);
        Assert.Same(cause, failure.InnerException);
    }

    [Fact]
    public void Send_WritesNothingWhenFormattingFails()
    {
        var output = new StringWriter();

        Assert.Throws<FormattingException>(() => ChannelOver(new Failing(new FormatException()), output).Send("x"));

        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Format_DoesNotWrapFatalFailures() =>
        Assert.Throws<OutOfMemoryException>(() => ChannelOver(new Failing(new OutOfMemoryException()), new StringWriter()).Render("x"));

    [Fact]
    public void Format_DoesNotWrapTwice()
    {
        var wrapped = new FormattingException(new Echo(), "x", new FormatException());

        Assert.Same(wrapped, Assert.Throws<FormattingException>(() => ChannelOver(new Failing(wrapped), new StringWriter()).Render("x")));
    }

    [Fact]
    public void Format_RefusesAMissingValueUnwrapped() =>
        Assert.Throws<ArgumentNullException>(() => ChannelOver(new Echo(), new StringWriter()).Render(null!));

    [Fact]
    public void Format_StillRendersNormally() =>
        Assert.Equal("hi", ChannelOver(new Echo(), new StringWriter()).Render("hi"));

    [Fact]
    public void Constructor_RefusesNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new FormattingException(null!, "x", new FormatException()));
        Assert.Throws<ArgumentNullException>(() => new FormattingException(new Echo(), null!, new FormatException()));
        Assert.Throws<ArgumentNullException>(() => new FormattingException(new Echo(), "x", null!));
    }
}
