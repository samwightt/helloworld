using Halcyon.Output.Formatting.Decorators;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Output.Writers;

public class FormattedLineWriterTests
{
    private sealed class UpperCase : ITextFormatter<string>
    {
        public string Format(string value) => value.ToUpperInvariant();
    }

    private sealed class StringLineWriter(ILineSink output, ITextFormatter<string> formatter)
        : FormattedLineWriter<string>(output, formatter)
    {
        public void Write(string value) => WriteFormatted(value);

        public string RenderOnly(string value) => Render(value);
    }

    [Fact]
    public void WriteFormatted_WritesTheFormattedValueAsOneLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new StringLineWriter(new TextWriterLineSink(output), new UpperCase()).Write("hi");

        Assert.Equal("HI\n", output.ToString());
    }

    [Fact]
    public void WriteFormatted_RejectsNullValue() =>
        Assert.Throws<ArgumentNullException>(() => new StringLineWriter(new TextWriterLineSink(new StringWriter()), new UpperCase()).Write(null!));

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new StringLineWriter(null!, new UpperCase()));

    [Fact]
    public void Constructor_RejectsNullFormatter() =>
        Assert.Throws<ArgumentNullException>(() => new StringLineWriter(new TextWriterLineSink(new StringWriter()), null!));

    [Fact]
    public void Render_ReturnsTheFormattedTextWithoutWritingIt()
    {
        var output = new StringWriter { NewLine = "\n" };

        var text = new StringLineWriter(new TextWriterLineSink(output), new UpperCase()).RenderOnly("hi");

        Assert.Equal("HI", text);
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Render_RejectsNullValue() =>
        Assert.Throws<ArgumentNullException>(() => new StringLineWriter(new TextWriterLineSink(new StringWriter()), new UpperCase()).RenderOnly(null!));
}
