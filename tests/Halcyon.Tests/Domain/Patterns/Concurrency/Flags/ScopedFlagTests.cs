using Halcyon.Domain.Patterns.Concurrency.Flags;
using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class ScopedFlagTests
{
    [Fact]
    public void IsRaised_IsFalseToBeginWith() => Assert.False(new ScopedFlag().IsRaised);

    [Fact]
    public void Hold_RaisesTheFlagWhileTheWorkRuns()
    {
        var flag = new ScopedFlag();
        var raisedDuring = false;

        flag.Hold(flag, f => raisedDuring = f.IsRaised);

        Assert.True(raisedDuring);
    }

    [Fact]
    public void Hold_LowersTheFlagAfterTheWork()
    {
        var flag = new ScopedFlag();

        flag.Hold("x", _ => { });

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void Hold_LowersTheFlagWhenTheWorkThrows()
    {
        var flag = new ScopedFlag();

        Assert.Throws<InvalidOperationException>(() => flag.Hold("x", _ => throw new InvalidOperationException()));

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void Hold_HandsTheStateToTheWork()
    {
        string? seen = null;

        new ScopedFlag().Hold("state", s => seen = s);

        Assert.Equal("state", seen);
    }

    [Fact]
    public void Hold_RejectsNullWorkWithoutRaisingTheFlag()
    {
        var flag = new ScopedFlag();

        Assert.Throws<ArgumentNullException>(() => flag.Hold("x", null!));

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryHold_RunsTheWorkAndReportsItDidWhenFree()
    {
        var ran = false;

        var result = new ScopedFlag().TryHold("x", _ => ran = true);

        Assert.True(result);
        Assert.True(ran);
    }

    [Fact]
    public void TryHold_RaisesTheFlagDuringTheWorkAndLowersItAfter()
    {
        var flag = new ScopedFlag();
        var raisedDuring = false;

        flag.TryHold(flag, f => raisedDuring = f.IsRaised);

        Assert.True(raisedDuring);
        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryHold_WhileRaised_RunsNothingAndReportsFalse()
    {
        var flag = new ScopedFlag();
        var innerRan = false;
        var innerResult = true;

        flag.Hold("x", _ => innerResult = flag.TryHold("y", _ => innerRan = true));

        Assert.False(innerResult);
        Assert.False(innerRan);
        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryHold_LowersTheFlagWhenTheWorkThrows()
    {
        var flag = new ScopedFlag();

        Assert.Throws<InvalidOperationException>(() => flag.TryHold("x", _ => throw new InvalidOperationException()));

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryHold_RejectsNullWork() =>
        Assert.Throws<ArgumentNullException>(() => new ScopedFlag().TryHold("x", null!));

    [Fact]
    public void TryRaise_UnderContention_GivesExactlyOneCallerTheScope()
    {
        var flag = new ScopedFlag();
        var scopes = new System.Collections.Concurrent.ConcurrentBag<FlagScope>();

        Parallel.For(0, 1000, _ =>
        {
            var scope = flag.TryRaise();
            if (scope is not null)
            {
                scopes.Add(scope);
            }
        });

        Assert.Single(scopes);
        Assert.True(flag.IsRaised);
        scopes.Single().Dispose();
        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void TryRaise_ScopeLowersTheFlagWhenDisposed()
    {
        var flag = new ScopedFlag();

        using (flag.TryRaise())
        {
            Assert.True(flag.IsRaised);
        }

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void WhyRefused_SaysItIsAReentryOnTheHoldingThread()
    {
        var flag = new ScopedFlag();
        string? why = null;

        flag.TryHold(0, _ => { Assert.False(flag.TryHold(0, _ => { })); why = flag.WhyRefused(); });

        Assert.Equal("It is being re-entered on the thread that is already running it.", why);
    }

    [Fact]
    public void WhyRefused_BlamesAnotherThreadWhenNothingIsHeldHere()
    {
        Assert.Equal("It is in use by another thread.", new ScopedFlag().WhyRefused());
    }

    [Fact]
    public void MissingWork_IsNamedForHoldAndTryHold()
    {
        var hold = Assert.Throws<ArgumentNullException>(() => new ScopedFlag().Hold("x", null!));
        var tryHold = Assert.Throws<ArgumentNullException>(() => new ScopedFlag().TryHold("x", null!));

        Assert.Contains("cannot be held without the work", hold.Message);
        Assert.Contains("cannot be tried without the work", tryHold.Message);
    }

    [Fact]
    public void WhyRefused_NamesTheHoldingThreadItsNameAndHowLongItHasBeenIn()
    {
        var flag = new ScopedFlag();
        using var inside = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = new Thread(() => flag.TryHold(0, _ =>
        {
            inside.Set();
            release.Wait();
        })) { Name = "greeter" };
        holder.Start();
        inside.Wait();

        var why = flag.WhyRefused();

        Assert.Matches($@"^It is in use by thread {holder.ManagedThreadId} \(greeter\)( for [0-9.]+ seconds), and this is ", why);
        Assert.EndsWith($"and this is {ThreadLabel.Current()}.", why);
        release.Set();
        holder.Join();
    }

    [Fact]
    public void WhyRefused_GoesBackToAnonymousOnceTheHolderLeaves()
    {
        var flag = new ScopedFlag();

        flag.TryHold(0, _ => { });

        Assert.Equal("It is in use by another thread.", flag.WhyRefused());
    }
}
