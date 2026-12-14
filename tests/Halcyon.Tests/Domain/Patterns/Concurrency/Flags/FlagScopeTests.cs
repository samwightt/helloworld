using Halcyon.Domain.Patterns.Concurrency.Flags;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class FlagScopeTests
{
    [Fact]
    public void Raising_RaisesImmediatelyAndLowersOnDispose()
    {
        var raised = false;

        var scope = FlagScope.Raising(() => raised = true, () => raised = false);
        Assert.True(raised);
        Assert.True(scope.IsOpen);

        scope.Dispose();
        Assert.False(raised);
        Assert.False(scope.IsOpen);
    }

    [Fact]
    public void Dispose_LowersOnlyOnce()
    {
        var lowered = 0;
        var scope = FlagScope.Raising(() => { }, () => lowered++);

        scope.Dispose();
        scope.Dispose();

        Assert.Equal(1, lowered);
    }

    [Fact]
    public void Using_LowersEvenWhenTheBodyThrows()
    {
        var raised = false;

        Assert.Throws<InvalidOperationException>(() => RunThenThrow(() => raised = true, () => raised = false));

        Assert.False(raised);
    }

    private static void RunThenThrow(Action raise, Action lower)
    {
        using var scope = FlagScope.Raising(raise, lower);
        throw new InvalidOperationException();
    }

    [Fact]
    public void Raising_RejectsNullDelegates()
    {
        Assert.Throws<ArgumentNullException>(() => FlagScope.Raising(null!, () => { }));
        Assert.Throws<ArgumentNullException>(() => FlagScope.Raising(() => { }, null!));
    }

    [Fact]
    public void Raising_DoesNotRaiseWhenTheLowerDelegateIsMissing()
    {
        var raised = false;

        Assert.Throws<ArgumentNullException>(() => FlagScope.Raising(() => raised = true, null!));

        Assert.False(raised);
    }

    [Fact]
    public void ScopedFlagRaise_HoldsTheFlagUntilDisposed()
    {
        var flag = new ScopedFlag();

        using (flag.Raise())
        {
            Assert.True(flag.IsRaised);
        }

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_WhenFree_RaisesUntilDisposed()
    {
        var flag = new ScopedFlag();

        using (var scope = flag.TryRaise())
        {
            Assert.NotNull(scope);
            Assert.True(flag.IsRaised);
        }

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_WhenRaised_ReturnsNullAndLeavesTheFlagRaised()
    {
        var flag = new ScopedFlag();
        using var outer = flag.Raise();

        Assert.Null(flag.TryRaise());
        Assert.True(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_RefusedAttemptDoesNotLowerTheOwnersFlag()
    {
        var flag = new ScopedFlag();
        using var outer = flag.Raise();

        using (flag.TryRaise())
        {
        }

        Assert.True(flag.IsRaised);
    }

    [Fact]
    public void Dispose_UnderRacingDisposals_LowersExactlyOnce()
    {
        var lowered = 0;
        var scope = FlagScope.Raising(() => { }, () => Interlocked.Increment(ref lowered));

        Parallel.For(0, 1000, _ => scope.Dispose());

        Assert.Equal(1, lowered);
        Assert.False(scope.IsOpen);
    }
}

public class FlagScopeAdoptingTests
{
    [Fact]
    public void Adopting_LowersOnceWhenDisposedAndDoesNotRaise()
    {
        var lowered = 0;
        var scope = FlagScope.Adopting(() => lowered++);
        Assert.True(scope.IsOpen);
        Assert.Equal(0, lowered);
        scope.Dispose();
        scope.Dispose();
        Assert.Equal(1, lowered);
        Assert.False(scope.IsOpen);
    }

    [Fact]
    public void Adopting_RefusesAMissingLowering() =>
        Assert.Throws<ArgumentNullException>(() => FlagScope.Adopting(null!));

    [Fact]
    public void TryHold_ReturnsAScopeThatLowersTheFlag()
    {
        var flag = new AtomicFlag();
        using (var scope = flag.TryHold())
        {
            Assert.NotNull(scope);
            Assert.True(flag.IsRaised);
            Assert.Null(flag.TryHold());
        }

        Assert.False(flag.IsRaised);
    }
}
