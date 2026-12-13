using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class GreetingWritersTests
{
    [Fact]
    public void For_WritesGreetingsToTheSinkInTheGivenLayout()
    {
        var output = new StringWriter { NewLine = "\n" };

        GreetingWriters.For(TextWriterLineSink.Over(output), new GreetingLayout(" ~ ", ".")).Write(Greeting.HelloWorld);

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void For_ReturnsASynchronizedWriter() =>
        Assert.IsType<SynchronizedGreetingWriter>(GreetingWriters.For(TextWriterLineSink.Over(new StringWriter()), GreetingLayout.Classic));

    [Fact]
    public void For_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingWriters.For(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => GreetingWriters.For(TextWriterLineSink.Over(new StringWriter()), null!));
    }

    [Fact]
    public void Terminal_HandsOutTheSameKindOfWriter() =>
        Assert.IsType<SynchronizedGreetingWriter>(Terminal.Over(new StringWriter(), new StringWriter()).GreetingWriter(GreetingLayout.Classic));
}
