using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class TextWriterLineSinkTests
{
    [Fact]
    public void WriteLine_AppendsTheLineToTheWriter()
    {
        var output = new StringWriter { NewLine = "\n" };
        var sink = new TextWriterLineSink(output);

        sink.WriteLine("one");
        sink.WriteLine("two");

        Assert.Equal("one\ntwo\n", output.ToString());
    }

    [Fact]
    public void WriteLine_RejectsNullLine() =>
        Assert.Throws<ArgumentNullException>(() => new TextWriterLineSink(new StringWriter()).WriteLine(null!));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new TextWriterLineSink(null!));
}
