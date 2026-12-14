using Halcyon.Output.Terminals.Streams.Stacking;
using Halcyon.Output.Terminals.Streams.Decorators;
using Halcyon.Output.Terminals.Streams;

namespace Halcyon.Tests.Output.Terminals.Streams.Decorators;

public class NonReentrantStreamSourceTests
{
    private sealed class FuncSource(Func<StreamPair> work) : IStreamSource
    {
        public StreamPair Streams() => work();
    }

    private static StreamPair NewPair() => new(new StringWriter(), new StringWriter());

    [Fact]
    public void Streams_ServesSequentialRequests()
    {
        var source = NonReentrantStreamSource.Over(new FuncSource(NewPair));

        Assert.NotNull(source.Streams());
        Assert.NotNull(source.Streams());
    }

    [Fact]
    public void Streams_WhenSupplyingAsksAgain_NamesTheLoop()
    {
        NonReentrantStreamSource? source = null;
        source = NonReentrantStreamSource.Over(new FuncSource(() => source!.Streams()));

        var ex = Assert.Throws<InvalidOperationException>(() => source.Streams());

        Assert.Contains("already supplying them", ex.Message);
    }

    [Fact]
    public void Streams_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var source = NonReentrantStreamSource.Over(new FuncSource(() => fail ? throw new IOException("closed") : NewPair()));

        Assert.Throws<IOException>(() => source.Streams());
        fail = false;

        Assert.NotNull(source.Streams());
    }

    [Fact]
    public void Stack_Safe_IsIdempotent()
    {
        var once = StreamSourceStack.Safe(new FuncSource(NewPair));

        Assert.Same(once, StreamSourceStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantStreamSource.Over(null!));
}
