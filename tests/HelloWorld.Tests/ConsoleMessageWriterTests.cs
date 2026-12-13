namespace HelloWorld.Tests;

public class ConsoleMessageWriterTests
{
    [Fact]
    public void Write_WritesMessageAsLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new ConsoleMessageWriter(output).Write("hi");

        Assert.Equal("hi\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new ConsoleMessageWriter(null!));
}
