using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Streams;

[Collection("Console")]
public class ConsoleStreamSourceTests
{
    [Fact]
    public void Streams_AreTheConsolesCurrentStreams()
    {
        var streams = ConsoleStreamSource.Instance.Streams();

        Assert.Same(Console.Out, streams.Output);
        Assert.Same(Console.Error, streams.Error);
    }

    [Fact]
    public void Streams_FollowRedirection()
    {
        var original = Console.Out;
        var redirected = new StringWriter();
        try
        {
            Console.SetOut(redirected);

            Assert.Same(Console.Out, ConsoleStreamSource.Instance.Streams().Output);
            Assert.NotSame(original, ConsoleStreamSource.Instance.Streams().Output);
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    [Fact]
    public void Instance_IsShared() => Assert.Same(ConsoleStreamSource.Instance, ConsoleStreamSource.Instance);

    [Fact]
    public void ConsoleTerminalSource_AsksTheStreamSource()
    {
        IStreamSource source = ConsoleStreamSource.Instance;

        Assert.Same(source.Streams().Output, ConsoleTerminalSource.Instance.Streams().Output);
    }
}
