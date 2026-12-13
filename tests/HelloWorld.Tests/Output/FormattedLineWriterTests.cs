using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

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
}
