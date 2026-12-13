namespace HelloWorld.Tests;

public class TextGreetingWriterTests
{
    [Fact]
    public void Write_WritesGreetingTextAsLine()
    {
        var output = new StringWriter { NewLine = "\n" };

        new TextGreetingWriter(output).Write(new Greeting("hi"));

        Assert.Equal("hi\n", output.ToString());
    }

    [Fact]
    public void Write_AppendsEachGreetingOnItsOwnLine()
    {
        var output = new StringWriter { NewLine = "\n" };
        var writer = new TextGreetingWriter(output);

        writer.Write(new Greeting("one"));
        writer.Write(new Greeting("two"));

        Assert.Equal("one\ntwo\n", output.ToString());
    }

    [Fact]
    public void Write_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(new StringWriter()).Write(null!));

    [Fact]
    public void Constructor_RejectsNullOutput() =>
        Assert.Throws<ArgumentNullException>(() => new TextGreetingWriter(null!));
}
