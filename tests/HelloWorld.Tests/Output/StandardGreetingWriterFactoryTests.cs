using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class StandardGreetingWriterFactoryTests
{
    [Fact]
    public void Create_WritesGreetingsToTheSinkInTheGivenLayout()
    {
        var output = new StringWriter { NewLine = "\n" };

        StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(output), new GreetingLayout(" ~ ", ".")).Write(Greeting.HelloWorld);

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void Create_ReturnsASynchronizedWriter() =>
        Assert.IsType<SynchronizedGreetingWriter>(StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(new StringWriter()), GreetingLayout.Classic));

    [Fact]
    public void Create_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => StandardGreetingWriterFactory.Instance.Create(null!, GreetingLayout.Classic));
        Assert.Throws<ArgumentNullException>(() => StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(new StringWriter()), null!));
    }

    [Fact]
    public void Instance_IsAGreetingWriterFactoryAndIsShared()
    {
        IGreetingWriterFactory factory = StandardGreetingWriterFactory.Instance;

        Assert.Same(factory, StandardGreetingWriterFactory.Instance);
    }

    [Fact]
    public void Terminal_HandsOutTheSameKindOfWriter() =>
        Assert.IsType<SynchronizedGreetingWriter>(Terminal.Over(new StringWriter(), new StringWriter()).GreetingWriter(GreetingLayout.Classic));
}
