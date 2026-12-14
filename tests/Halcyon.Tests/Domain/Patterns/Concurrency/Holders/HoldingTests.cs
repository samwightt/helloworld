using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class HoldingTests
{
    [Fact]
    public void ByCurrentThread_RecordsTheCallerAsTheHolder()
    {
        var holding = Holding.ByCurrentThread();

        Assert.True(holding.IsCurrentThread);
        Assert.StartsWith(ThreadLabel.Current() + " for ", holding.Describe());
    }

    [Fact]
    public void IsCurrentThread_IsFalseOnAnotherThread()
    {
        var holding = Holding.ByCurrentThread();
        var seenElsewhere = true;
        var other = new Thread(() => seenElsewhere = holding.IsCurrentThread);

        other.Start();
        other.Join();

        Assert.False(seenElsewhere);
    }

    [Fact]
    public void Elapsed_GrowsWhileTheHolderStaysIn()
    {
        var holding = Holding.ByCurrentThread();

        Thread.Sleep(20);

        Assert.True(holding.Elapsed >= TimeSpan.FromMilliseconds(15));
    }

    [Fact]
    public void Describe_SaysSecondsWithUpToThreeDecimals() =>
        Assert.Matches(@" for [0-9]+(\.[0-9]{1,3})? seconds$", Holding.ByCurrentThread().Describe());

    [Fact]
    public void Describe_SaysHowDeepTheHolderHasNestedAndForgetsItAgain()
    {
        var holding = Holding.ByCurrentThread();

        Assert.DoesNotContain("nested", holding.Describe());
        holding.Nest();
        holding.Nest();
        Assert.EndsWith(", nested 3 deep", holding.Describe());
        holding.Unnest();
        holding.Unnest();
        Assert.DoesNotContain("nested", holding.Describe());
    }
}
