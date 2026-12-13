using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Streams;

public class CheckedStreamSourceTests
{
    private sealed class FixedSource(StreamPair? streams) : IStreamSource
    {
        public StreamPair Streams() => streams!;
    }

    [Fact]
    public void Streams_PassesTheWrappedStreamsThrough()
    {
        var streams = new StreamPair(new StringWriter(), new StringWriter());

        Assert.Same(streams, CheckedStreamSource.Over(new FixedSource(streams)).Streams());
    }

    [Fact]
    public void Streams_FailsClearlyWhenTheWrappedSourceSuppliesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedStreamSource.Over(new FixedSource(null)).Streams());

        Assert.Contains("no streams", failure.Message);
    }

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedStreamSource.Over(null!));

    [Fact]
    public void Safe_ChecksTheSourceItIsGiven() =>
        Assert.Throws<InvalidOperationException>(() => StreamSourceStack.Safe(new FixedSource(null)).Streams());

    [Fact]
    public void Safe_StillSuppliesStreamsFromAGoodSource()
    {
        var streams = new StreamPair(new StringWriter(), new StringWriter());

        Assert.Same(streams, StreamSourceStack.Safe(new FixedSource(streams)).Streams());
    }

    [Fact]
    public void Safe_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => StreamSourceStack.Safe(null!));

    [Fact]
    public void ConsoleTerminalSource_SuppliesTheStandardStreamsThroughTheCheckedSource() =>
        Assert.NotNull(ConsoleTerminalSource.Instance.Streams());
}
