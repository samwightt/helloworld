using Halcyon.Output.Terminals.Streams.Stacking;
using Halcyon.Output.Terminals.Streams.Decorators;
using Halcyon.Output.Terminals.Streams;

namespace Halcyon.Tests.Output.Terminals.Streams.Decorators;

public class SynchronizedStreamSourceTests
{
    private sealed class FuncSource(Func<StreamPair> work) : IStreamSource
    {
        public StreamPair Streams() => work();
    }

    private static StreamPair NewPair() => new(new StringWriter(), new StringWriter());

    [Fact]
    public void Streams_PassesTheInnerSourcesStreamsThrough()
    {
        var pair = NewPair();

        Assert.Same(pair, SynchronizedStreamSource.Over(new FuncSource(() => pair)).Streams());
    }

    [Fact]
    public void Streams_LetsOnlyOneThreadAskAtATime()
    {
        var inside = 0;
        var overlapped = false;
        var source = SynchronizedStreamSource.Over(new FuncSource(() =>
        {
            overlapped |= Interlocked.Increment(ref inside) > 1;
            Thread.SpinWait(2000);
            Interlocked.Decrement(ref inside);
            return NewPair();
        }));

        Parallel.For(0, 200, _ => source.Streams());

        Assert.False(overlapped);
    }

    [Fact]
    public void Streams_GivesUpItsTurnWhenTheInnerSourceFails()
    {
        var fail = true;
        var source = SynchronizedStreamSource.Over(new FuncSource(() => fail ? throw new IOException("x") : NewPair()));

        Assert.Throws<IOException>(() => source.Streams());
        fail = false;

        Assert.NotNull(source.Streams());
    }

    [Fact]
    public void Over_RefusesNull() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedStreamSource.Over(null!));

    [Fact]
    public void TheStandardStack_SharedByThreads_NeverMistakesAnotherThreadForReentry()
    {
        var shared = StreamSourceStack.Safe(new FuncSource(() => { Thread.SpinWait(500); return NewPair(); }));
        var failures = new System.Collections.Concurrent.ConcurrentBag<Exception>();

        Parallel.For(0, 400, _ =>
        {
            try { shared.Streams(); }
            catch (Exception e) { failures.Add(e); }
        });

        Assert.Empty(failures);
    }

    [Fact]
    public void TheStandardStack_StillReportsANestedRequestOnTheSameThread()
    {
        IStreamSource? stacked = null;
        stacked = StreamSourceStack.Safe(new FuncSource(() => stacked!.Streams()));

        Assert.Throws<InvalidOperationException>(() => stacked.Streams());
    }

    [Fact]
    public void TheStandardStack_IsNotWrappedAgain()
    {
        var stacked = StreamSourceStack.Safe(new FuncSource(NewPair));

        Assert.Same(stacked, StreamSourceStack.Safe(stacked));
    }
}
