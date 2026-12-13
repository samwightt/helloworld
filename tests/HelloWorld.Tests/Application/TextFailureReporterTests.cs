using HelloWorld.Output;
using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class TextFailureReporterTests
{
    [Fact]
    public void Report_WritesTheMessageAsAnErrorLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextFailureReporter(new TextWriterLineSink(output)).Report(new InvalidOperationException("boom"));

        Assert.Equal("error: boom\n", output.ToString());
    }

    [Fact]
    public void Report_RejectsNullFailure() =>
        Assert.Throws<ArgumentNullException>(() => new TextFailureReporter(new TextWriterLineSink(new StringWriter())).Report(null!));

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new TextFailureReporter(null!));
}
