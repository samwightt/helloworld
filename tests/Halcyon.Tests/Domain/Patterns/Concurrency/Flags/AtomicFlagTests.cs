using Halcyon.Domain.Patterns.Concurrency.Flags;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class AtomicFlagTests
{
    [Fact]
    public void IsRaised_IsFalseToBeginWith() => Assert.False(new AtomicFlag().IsRaised);

    [Fact]
    public void Raise_RaisesTheFlag()
    {
        var flag = new AtomicFlag();

        flag.Raise();

        Assert.True(flag.IsRaised);
    }

    [Fact]
    public void Raise_WhenAlreadyRaised_LeavesItRaised()
    {
        var flag = new AtomicFlag();
        flag.Raise();

        flag.Raise();

        Assert.True(flag.IsRaised);
    }

    [Fact]
    public void Lower_LowersTheFlag()
    {
        var flag = new AtomicFlag();
        flag.Raise();

        flag.Lower();

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void Lower_WhenAlreadyLowered_LeavesItLowered()
    {
        var flag = new AtomicFlag();

        flag.Lower();

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_RaisesALoweredFlagAndSaysSo()
    {
        var flag = new AtomicFlag();

        Assert.True(flag.TryRaise());
        Assert.True(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_RefusesARaisedFlagAndLeavesItRaised()
    {
        var flag = new AtomicFlag();
        flag.Raise();

        Assert.False(flag.TryRaise());
        Assert.True(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_UnderContention_LetsExactlyOneCallerWin()
    {
        var flag = new AtomicFlag();
        var winners = 0;

        Parallel.For(0, 1000, _ =>
        {
            if (flag.TryRaise())
            {
                Interlocked.Increment(ref winners);
            }
        });

        Assert.Equal(1, winners);
    }

    [Fact]
    public void Hold_RaisesTheFlagUntilTheScopeIsDisposed()
    {
        var flag = new AtomicFlag();

        var scope = flag.Hold();
        Assert.True(flag.IsRaised);
        Assert.True(scope.IsOpen);
        scope.Dispose();

        Assert.False(flag.IsRaised);
        Assert.False(scope.IsOpen);
    }

    [Fact]
    public void TryHold_ReturnsAScopeThatLowersTheFlagOnDispose()
    {
        var flag = new AtomicFlag();

        using (var scope = flag.TryHold())
        {
            Assert.NotNull(scope);
            Assert.True(flag.IsRaised);
        }

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryHold_WhenRaised_ReturnsNullAndLeavesTheFlagRaised()
    {
        var flag = new AtomicFlag();
        flag.Raise();

        Assert.Null(flag.TryHold());
        Assert.True(flag.IsRaised);
    }
}
