using HelloWorld.Composition;
using HelloWorld.Output;

namespace HelloWorld.Tests.Composition;

public class ConsoleApplicationFactoryTests
{
    [Fact]
    public void Create_ProducesAnAppThatGreetsOnStandardOutput()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter();

        var code = new ConsoleApplicationFactory(output, error).Create().Run();

        Assert.True(code.IsSuccess);
        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void Create_ReturnsAFreshAppEachTime()
    {
        var factory = new ConsoleApplicationFactory(new StringWriter(), new StringWriter());

        Assert.NotSame(factory.Create(), factory.Create());
    }

    [Fact]
    public void Constructor_RejectsNullStandardOutput() =>
        Assert.Throws<ArgumentNullException>(() => new ConsoleApplicationFactory(null!, new StringWriter()));

    [Fact]
    public void Constructor_RejectsNullStandardError() =>
        Assert.Throws<ArgumentNullException>(() => new ConsoleApplicationFactory(new StringWriter(), null!));

    [Fact]
    public void Create_OverATerminal_GreetsOnItsOutput()
    {
        var output = new StringWriter { NewLine = "\n" };

        new ConsoleApplicationFactory(Terminal.Over(output, new StringWriter())).Create().Run();

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => new ConsoleApplicationFactory((Terminal)null!));
}
