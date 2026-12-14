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

    [Fact]
    public void Message_SaysNothingExtraForAFirstRequest() =>
        Assert.Equal("Could not format a String with Echo", new FormattingException(new Echo(), "x", new FormatException()).Message);

    [Fact]
    public void Message_SaysWhereARepeatFailureFell()
    {
        var late = new FormattingException(new Echo(), "x", new FormatException(), 3);
        var again = new FormattingException(new Echo(), "x", new FormatException(), 4, 1);
        var many = new FormattingException(new Echo(), "x", new FormatException(), 5, 2);

        Assert.EndsWith("(request 3)", late.Message);
        Assert.EndsWith("(request 4, after 1 earlier failure)", again.Message);
        Assert.EndsWith("(request 5, after 2 earlier failures)", many.Message);
        Assert.Equal((5, 2), (many.Sequence, many.EarlierFailures));
    }

    [Fact]
    public void Constructor_RejectsImpossibleCounts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FormattingException(new Echo(), "x", new FormatException(), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FormattingException(new Echo(), "x", new FormatException(), 1, -1));
    }

    private sealed class FailsOn(string bad) : ITextFormatter<string>
    {
        public string Format(string value) => value == bad ? throw new FormatException() : value;
    }

    [Fact]
    public void Channel_NumbersRequestsAndCountsEarlierFailures()
    {
        var channel = ChannelOver(new FailsOn("bad"), new StringWriter());

        var first = Assert.Throws<FormattingException>(() => channel.Render("bad"));
        channel.Render("ok");
        var third = Assert.Throws<FormattingException>(() => channel.Render("bad"));

        Assert.Equal((1, 0), (first.Sequence, first.EarlierFailures));
        Assert.Equal((3, 1), (third.Sequence, third.EarlierFailures));
        Assert.EndsWith("(request 3, after 1 earlier failure)", third.Message);
    }

    [Fact]
    public void GreetingWriter_SaysWhatIsMissingWhenGivenNoGreeting()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new Halcyon.Output.Writers.TextGreetingWriter(TextWriterLineSink.Over(new StringWriter())).Write(null!));

        Assert.Equal("greeting", failure.ParamName);
        Assert.Contains("nothing to write without a greeting", failure.Message);
    }

    [Fact]
    public void Channel_NamesTheValueTypeWhenTheValueIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ChannelOver(new Echo(), new StringWriter()).Render(null!));

        Assert.Contains("formatting channel for String was asked to format a missing value", failure.Message);
    }
}
