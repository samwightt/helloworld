using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Sources;

[Collection("Console")]
public class ConsoleTerminalSourceTests
{
    [Fact]
    public void Open_WritesToTheCurrentConsoleStreams()
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Console.SetError(error);

            var terminal = ConsoleTerminalSource.Instance.Open();
            terminal.Output.WriteLine("out");
            terminal.Error.WriteLine("err");

            Assert.Equal("out\n", output.ToString());
            Assert.Equal("err\n", error.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Open_ReflectsTheConsoleAtTheMomentItIsCalled()
    {
        var originalOut = Console.Out;
        var first = new StringWriter { NewLine = "\n" };
        var second = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(first);
            var firstTerminal = ConsoleTerminalSource.Instance.Open();
            Console.SetOut(second);
            var secondTerminal = ConsoleTerminalSource.Instance.Open();

            firstTerminal.Output.WriteLine("a");
            secondTerminal.Output.WriteLine("b");

            Assert.Equal("a\n", first.ToString());
            Assert.Equal("b\n", second.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Instance_IsSharedAndIsATerminalSource()
    {
        Assert.Same(ConsoleTerminalSource.Instance, ConsoleTerminalSource.Instance);
        Assert.IsAssignableFrom<ITerminalSource>(ConsoleTerminalSource.Instance);
    }

    [Fact]
    public void Terminal_StandardOpensThroughTheConsoleSource()
    {
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);

            Terminal.Standard().Output.WriteLine("via standard");

            Assert.Equal("via standard\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    private sealed class FixedSource(Terminal? terminal) : ITerminalSource
    {
        public Terminal Open() => terminal!;
    }

    [Fact]
    public void From_ReturnsTheTerminalTheSourceOpens()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.Same(terminal, Terminal.From(new FixedSource(terminal)));
    }

    [Fact]
    public void From_FailsClearlyWhenTheSourceOpensNothing()
    {
        var failure = Assert.ThrowsAny<InvalidOperationException>(() => Terminal.From(new FixedSource(null)));

        Assert.Contains("no terminal", failure.Message);
    }

    [Fact]
    public void From_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => Terminal.From(null!));

    [Fact]
    public void Streams_CapturesTheConsoleAsItIsNow()
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter();
        var error = new StringWriter();
        try
        {
            Console.SetOut(output);
            Console.SetError(error);

            var streams = ConsoleTerminalSource.Instance.Streams();

            Assert.Same(Console.Out, streams.Output);
            Assert.Same(Console.Error, streams.Error);
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }
}
