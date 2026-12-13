namespace HelloWorld.Tests;

public class ConsoleGreetingWriterTests
{
    [Fact]
    public void Write_WritesGreetingTextAsLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new ConsoleGreetingWriter(output).Write(new Greeting("hi"));

        Assert.Equal("hi\n", output.ToString());
    }

    [Fact]
    public void Write_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => new ConsoleGreetingWriter(new StringWriter()).Write(null!));

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new ConsoleGreetingWriter(null!));
}
