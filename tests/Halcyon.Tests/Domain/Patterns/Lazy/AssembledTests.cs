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

    [Fact]
    public void Value_NamesTheTypeItWasAssembling()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Assembled<string>.By(() => null).Value);

        Assert.Equal("The assembly of a String produced nothing (a lambda in AssembledTests made it).", failure.Message);
    }

    [Fact]
    public void Value_SaysWhenAFailedAssemblyIsTriedAgainAndFailsAgain()
    {
        var assembled = Assembled<string>.By(() => null);

        Assert.Throws<InvalidOperationException>(() => assembled.Value);
        var second = Assert.Throws<InvalidOperationException>(() => assembled.Value);
        var third = Assert.Throws<InvalidOperationException>(() => assembled.Value);

        Assert.Equal("The assembly of a String produced nothing (attempt 2; the one before failed: The assembly of a String produced nothing (a lambda in AssembledTests made it)) (a lambda in AssembledTests made it).", second.Message);
        Assert.Contains("(attempt 3; the one before failed:", third.Message);
    }

    [Fact]
    public void Value_CountsAnAssemblyThatThrewAsAnAttempt()
    {
        var calls = 0;
        var assembled = Assembled<string>.By(() => ++calls == 1 ? throw new IOException("boom") : null);

        Assert.Throws<IOException>(() => assembled.Value);
        var failure = Assert.Throws<InvalidOperationException>(() => assembled.Value);

        Assert.Contains("(attempt 2; the one before failed: boom)", failure.Message);
    }

    [Fact]
    public void Value_QuotesAMultiLineEarlierFailureOnOneLineInsteadOfMaskingIt()
    {
        var calls = 0;
        var assembled = Assembled<string>.By(() => ++calls == 1 ? throw new IOException("first line\nsecond   line\r\n") : null);

        Assert.Throws<IOException>(() => assembled.Value);
        var failure = Assert.Throws<InvalidOperationException>(() => assembled.Value);

        Assert.Contains("the one before failed: first line second line)", failure.Message);
    }

    [Fact]
    public void Value_QuotesOnlyTheStartOfAVeryLongEarlierFailure()
    {
        var calls = 0;
        var assembled = Assembled<string>.By(() => ++calls == 1 ? throw new IOException(new string('x', 500)) : null);

        Assert.Throws<IOException>(() => assembled.Value);
        var failure = Assert.Throws<InvalidOperationException>(() => assembled.Value);

        Assert.Contains($"{new string('x', 119)}…)", failure.Message);
    }

    [Fact]
    public void Value_NamesTheTypeWhenAnAssemblyAsksForItself()
    {
        Assembled<string>? assembled = null;
        assembled = Assembled<string>.By(() => assembled!.Value);

        var failure = Assert.Throws<InvalidOperationException>(() => assembled.Value);

        Assert.Contains("assembly of a String asked for the value", failure.Message);
    }
}
