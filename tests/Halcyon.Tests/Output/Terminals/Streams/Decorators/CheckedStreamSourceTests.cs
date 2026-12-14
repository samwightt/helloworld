using Halcyon.Output.Terminals.Streams.Stacking;
using Halcyon.Output.Terminals.Streams.Decorators;
using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Terminals;

namespace Halcyon.Tests.Output.Terminals.Streams.Decorators;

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

        Assert.Contains("The stream source FixedSource supplied no streams. It supplied nothing itself.", failure.Message);
    }

    private sealed class DroppingSource(IStreamSource inner) : Halcyon.Domain.Patterns.Decoration.Decorator<IStreamSource>(inner), IStreamSource
    {
        public StreamPair Streams() => null!;
    }

    [Fact]
    public void Streams_OfAChain_NamesTheChainAndBlamesTheInnermostOrTheDecoratorAboveIt()
    {
        var chain = CheckedStreamSource.Over(new DroppingSource(new FixedSource(new StreamPair(new StringWriter(), new StringWriter()))));

        var failure = Assert.Throws<InvalidOperationException>(() => chain.Streams());

        Assert.Contains("The stream source DroppingSource > FixedSource supplied no streams.", failure.Message);
        Assert.Contains("Either FixedSource, the innermost, supplied nothing or the decorator DroppingSource dropped the streams.", failure.Message);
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

    [Fact]
    public void Streams_SaysWhichRequestCameBackEmpty()
    {
        var source = CheckedStreamSource.Over(new FixedSource(null));

        var first = Assert.Throws<InvalidOperationException>(() => source.Streams());
        var second = Assert.Throws<InvalidOperationException>(() => source.Streams());

        Assert.DoesNotContain("(request", first.Message);
        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
