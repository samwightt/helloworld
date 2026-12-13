using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns.Lazy;

public class LazyTableTests
{
    [Fact]
    public void Get_CreatesNothingUntilAnEntryIsAskedFor()
    {
        var created = 0;

        _ = LazyTable<string>.Of(5, i =>
        {
            created++;
            return i.ToString();
        });

        Assert.Equal(0, created);
    }

    [Fact]
    public void Get_CreatesTheEntryForThePositionAskedFor()
    {
        var table = LazyTable<string>.Of(5, i => $"entry {i}");

        Assert.Equal("entry 3", table.Get(3));
    }

    [Fact]
    public void Get_CreatesEachEntryOnceAndReturnsTheSameInstance()
    {
        var created = 0;
        var table = LazyTable<object>.Of(3, _ =>
        {
            created++;
            return new object();
        });

        var first = table.Get(1);

        Assert.Same(first, table.Get(1));
        Assert.Equal(1, created);
        Assert.NotSame(first, table.Get(2));
        Assert.Equal(2, created);
    }

    [Fact]
    public void Get_GivesRacingCallersTheSameInstance()
    {
        var table = LazyTable<object>.Of(1, _ => new object());
        var seen = new object[64];

        Parallel.For(0, seen.Length, i => seen[i] = table.Get(0));

        Assert.All(seen, entry => Assert.Same(seen[0], entry));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    [InlineData(100)]
    public void Get_RefusesPositionsOutsideTheTable(int index) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LazyTable<string>.Of(3, i => "x").Get(index));

    [Fact]
    public void Get_NamesTheBreachWhenTheFactoryCreatesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => LazyTable<string>.Of(2, _ => null).Get(0));

        Assert.Contains("created nothing", failure.Message);
    }

    [Fact]
    public void Get_RetriesAfterAFactoryThatCreatedNothing()
    {
        var attempts = 0;
        var table = LazyTable<string>.Of(1, _ => ++attempts == 1 ? null : "ok");

        Assert.Throws<InvalidOperationException>(() => table.Get(0));
        Assert.Equal("ok", table.Get(0));
    }

    [Fact]
    public void Of_RejectsABadSizeOrFactory()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LazyTable<string>.Of(-1, _ => "x"));
        Assert.Throws<ArgumentNullException>(() => LazyTable<string>.Of(1, null!));
    }

    [Fact]
    public void Of_AllowsAnEmptyTableThatHoldsNothing() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LazyTable<string>.Of(0, _ => "x").Get(0));
}
