using Halcyon.Output.Terminals.Streams.Stacking;
using Halcyon.Output.Terminals.Streams.Decorators;
using Halcyon.Output.Terminals.Streams;

namespace Halcyon.Tests.Output.Terminals.Streams.Stacking;

public class StreamSourceLayersTests
{
    private sealed class FixedSource(StreamPair? streams) : IStreamSource
    {
        public StreamPair Streams() => streams!;
    }

    [Fact]
    public void Checked_WrapsInTheCheckedSource() =>
        Assert.IsType<CheckedStreamSource>(StreamSourceLayers.Checked.Wrap(new FixedSource(null)));

    [Fact]
    public void Safe_PassesGoodStreamsThrough()
    {
        var streams = new StreamPair(new StringWriter(), new StringWriter());

        Assert.Same(streams, StreamSourceStack.Safe(new FixedSource(streams)).Streams());
    }

    [Fact]
    public void Safe_FailsWhenTheSourceSuppliesNothing() =>
        Assert.Throws<InvalidOperationException>(() => StreamSourceStack.Safe(new FixedSource(null)).Streams());

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => StreamSourceStack.Safe(null!));
}
