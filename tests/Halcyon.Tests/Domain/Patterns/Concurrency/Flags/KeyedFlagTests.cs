using Halcyon.Domain.Patterns.Concurrency.Flags;

namespace Halcyon.Tests.Domain.Patterns.Concurrency.Flags;

public class KeyedFlagTests
{
    [Fact]
    public void TryHold_HoldsAKeyOnceAndReleasesItOnDispose()
    {
        var flag = new KeyedFlag<int>();
        using (var scope = flag.TryHold(3))
        {
            Assert.NotNull(scope);
            Assert.True(flag.IsHeldHere(3));
            Assert.Equal(1, flag.HeldHere);
            Assert.Null(flag.TryHold(3));
        }

        Assert.False(flag.IsHeldHere(3));
        Assert.Equal(0, flag.HeldHere);
        using var again = flag.TryHold(3);
        Assert.NotNull(again);
    }

    [Fact]
    public void TryHold_LetsDifferentKeysBeHeldTogether()
    {
        var flag = new KeyedFlag<string>();
        using var a = flag.TryHold("a");
        using var b = flag.TryHold("b");
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(2, flag.HeldHere);
    }

    [Fact]
    public async Task TryHold_IsPerThread()
    {
        var flag = new KeyedFlag<int>();
        var seen = await Task.Run(() =>
        {
            using var mine = flag.TryHold(1);
            var theirs = Task.Factory.StartNew(
                () =>
                {
                    using var held = flag.TryHold(1);
                    return held is not null;
                },
                TaskCreationOptions.LongRunning).GetAwaiter().GetResult();
            return (Mine: mine is not null, Theirs: theirs, StillMine: flag.IsHeldHere(1));
        });
        Assert.True(seen.Mine);
        Assert.True(seen.Theirs);
        Assert.True(seen.StillMine);
    }

    [Fact]
    public async Task ADisposedScopeReleasesOnItsOwnThreadsSetEvenWhenDisposedElsewhere()
    {
        var flag = new KeyedFlag<int>();
        var scope = flag.TryHold(7)!;
        await Task.Run(scope.Dispose);
        Assert.False(flag.IsHeldHere(7));
    }

    [Fact]
    public void ANullKeyIsRefused()
    {
        var flag = new KeyedFlag<string>();
        Assert.Throws<ArgumentNullException>(() => flag.TryHold(null!));
        Assert.Throws<ArgumentNullException>(() => flag.IsHeldHere(null!));
    }

    [Fact]
    public void DescribeHeldHere_SaysNoneThenSortsTheKeys()
    {
        var flag = new KeyedFlag<int>();
        Assert.Equal("none", flag.DescribeHeldHere());
        using var b = flag.TryHold(20);
        using var a = flag.TryHold(3);
        Assert.Equal("3, 20", flag.DescribeHeldHere());
    }

    [Fact]
    public void DescribeHeldHere_CountsKeysPastTheFifth()
    {
        var flag = new KeyedFlag<int>();
        var scopes = Enumerable.Range(1, 8).Select(flag.TryHold).ToList();
        Assert.Equal("1, 2, 3, 4, 5 and 3 more", flag.DescribeHeldHere());
        scopes.ForEach(scope => scope!.Dispose());
    }

    [Fact]
    public void DescribeHeldHere_SortsKeysWithoutAnOrderByTheirText()
    {
        var flag = new KeyedFlag<object>();
        var second = new Tagged("b");
        var first = new Tagged("a");
        using var one = flag.TryHold(second);
        using var two = flag.TryHold(first);
        Assert.Equal("a, b", flag.DescribeHeldHere());
    }

    private sealed class Tagged(string tag)
    {
        public override string ToString() => tag;
    }
}
