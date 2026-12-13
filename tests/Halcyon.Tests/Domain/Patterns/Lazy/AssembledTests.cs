using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns.Lazy;

public class AssembledTests
{
    [Fact]
    public void By_DoesNotAssembleUntilTheValueIsRead()
    {
        var calls = 0;

        var assembled = Assembled<string>.By(() => { calls++; return "x"; });

        Assert.Equal(0, calls);
        Assert.False(assembled.IsAssembled);
    }

    [Fact]
    public void Value_AssemblesOnceAndReturnsTheSameInstance()
    {
        var calls = 0;
        var assembled = Assembled<object>.By(() => { calls++; return new object(); });

        var first = assembled.Value;
        var second = assembled.Value;

        Assert.Same(first, second);
        Assert.Equal(1, calls);
        Assert.True(assembled.IsAssembled);
    }

    [Fact]
    public void Value_WhenTheAssemblyProducesNothing_FailsAndTriesAgainNextTime()
    {
        var calls = 0;
        var assembled = Assembled<string>.By(() => ++calls == 1 ? null : "ok");

        var failure = Assert.Throws<InvalidOperationException>(() => assembled.Value);

        Assert.Contains("produced nothing", failure.Message);
        Assert.False(assembled.IsAssembled);
        Assert.Equal("ok", assembled.Value);
    }

    [Fact]
    public void Value_WhenTheAssemblyThrows_PropagatesAndTriesAgainNextTime()
    {
        var calls = 0;
        var assembled = Assembled<string>.By(() => ++calls == 1 ? throw new IOException("boom") : "ok");

        Assert.Throws<IOException>(() => assembled.Value);

        Assert.Equal("ok", assembled.Value);
    }

    [Fact]
    public void Value_UnderRacingReaders_AssemblesExactlyOnce()
    {
        var calls = 0;
        var assembled = Assembled<object>.By(() => { Interlocked.Increment(ref calls); Thread.Sleep(20); return new object(); });

        var values = Enumerable.Range(0, 8).AsParallel().Select(_ => assembled.Value).ToArray();

        Assert.Equal(1, calls);
        Assert.All(values, v => Assert.Same(values[0], v));
    }

    [Fact]
    public void By_RejectsNullAssembly() =>
        Assert.Throws<ArgumentNullException>(() => Assembled<string>.By(null!));

    [Fact]
    public void Value_WhenTheAssemblyAsksForItself_ReportsTheLoopInsteadOfRecursing()
    {
        Assembled<string>? self = null;
        self = Assembled<string>.By(() => self!.Value);

        var ex = Assert.Throws<InvalidOperationException>(() => self.Value);

        Assert.Contains("asked for the value it was assembling", ex.Message);
        Assert.False(self.IsAssembled);
    }

    [Fact]
    public void IsAssembled_FlipsOnceTheValueIsRead()
    {
        var assembled = Assembled<string>.By(() => "x");

        Assert.False(assembled.IsAssembled);
        _ = assembled.Value;
        Assert.True(assembled.IsAssembled);
    }
}
