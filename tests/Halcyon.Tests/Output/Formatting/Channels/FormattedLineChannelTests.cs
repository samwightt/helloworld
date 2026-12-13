using Halcyon.Output.Formatting.Channels;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Formatting.Channels;

public class FormattedLineChannelTests
{
    private sealed class UpperFormatter : ITextFormatter<string>
    {
        public string Format(string value) => value.ToUpperInvariant();
    }

    private static (FormattedLineChannel<string> Channel, StringWriter Output) Create()
    {
        var output = new StringWriter { NewLine = "\n" };
        return (new FormattedLineChannel<string>(TextWriterLineSink.Over(output), new UpperFormatter()), output);
    }

    [Fact]
    public void Send_WritesTheFormattedValueAsALine()
    {
        var (channel, output) = Create();

        channel.Send("hi");
        channel.Send("there");

        Assert.Equal("HI\nTHERE\n", output.ToString());
    }

    [Fact]
    public void Render_FormatsWithoutWriting()
    {
        var (channel, output) = Create();

        Assert.Equal("HI", channel.Render("hi"));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void RenderAndSend_RejectNullValues()
    {
        var (channel, output) = Create();

        Assert.Throws<ArgumentNullException>(() => channel.Render(null!));
        Assert.Throws<ArgumentNullException>(() => channel.Send(null!));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullCollaborators()
    {
        Assert.Throws<ArgumentNullException>(() => new FormattedLineChannel<string>(null!, new UpperFormatter()));
        Assert.Throws<ArgumentNullException>(() => new FormattedLineChannel<string>(TextWriterLineSink.Over(new StringWriter()), null!));
    }

    [Fact]
    public void Over_BuildsAChannelThatFormatsAndWrites()
    {
        var output = new StringWriter { NewLine = "\n" };

        FormattedLineChannel<string>.Over(TextWriterLineSink.Over(output), new UpperFormatter()).Send("ok");

        Assert.Equal("OK\n", output.ToString());
    }

    [Fact]
    public void Over_RejectsNullCollaborators()
    {
        Assert.Throws<ArgumentNullException>(() => FormattedLineChannel<string>.Over(null!, new UpperFormatter()));
        Assert.Throws<ArgumentNullException>(() => FormattedLineChannel<string>.Over(TextWriterLineSink.Over(new StringWriter()), null!));
    }
}
