using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Factories;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Composition.Factories;

[Collection("Console")]
public class ConsoleApplicationFactoryTests
{
    [Fact]
    public void Create_ProducesAnAppThatGreetsOnStandardOutput()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter();

        var code = new ConsoleApplicationFactory(Terminal.Over(output, error)).Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void Create_ReturnsAFreshAppEachTime()
    {
        var factory = new ConsoleApplicationFactory(Terminal.Over(new StringWriter(), new StringWriter()));

        Assert.NotSame(factory.Create(), factory.Create());
    }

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

    [Fact]
    public void Standard_GreetsOnTheRealStandardOutput()
    {
        var originalOut = Console.Out;
        var captured = new StringWriter { NewLine = "\n" };
        Console.SetOut(captured);
        try
        {
            var code = ConsoleApplicationFactory.Standard().Create().Run();

            Assert.Equal(ExitCode.Success, code);
            Assert.Equal("Hello, World!\n", captured.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }
}
