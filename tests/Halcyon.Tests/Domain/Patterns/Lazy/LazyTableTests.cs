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

        Assert.Contains("created nothing (a lambda in LazyTableTests made it). Position", failure.Message);
        Assert.Contains("Position 0 of 2.", failure.Message);
        Assert.Contains("Being created on this thread: 0.", failure.Message);
    }

    [Fact]
    public void Get_RefusesAFactoryThatAsksForItsOwnEntry()
    {
        LazyTable<string>? table = null;
        table = LazyTable<string>.Of(3, i => table!.Get(i));

        var failure = Assert.IsType<InvalidOperationException>(Assert.Throws<LazyTableException>(() => table.Get(1)).InnerException);

        Assert.Contains("asked for the entry it was creating", failure.Message);
        Assert.Contains("Position 1 of 3.", failure.Message);
        Assert.Contains("Being created on this thread: 1.", failure.Message);
    }

    [Fact]
    public void Get_NamesEveryEntryTheThreadWasCreatingWhenItWasRefused()
    {
        LazyTable<string>? table = null;
        table = LazyTable<string>.Of(4, i => i < 2 ? table!.Get(i + 1) : table!.Get(1));

        var failure = Assert.IsType<InvalidOperationException>(FirstInner(Assert.Throws<LazyTableException>(() => table.Get(0))));

        Assert.Contains("Being created on this thread: 0, 1, 2.", failure.Message);
    }

    private static Exception FirstInner(Exception failure) =>
        failure.InnerException is LazyTableException inner ? FirstInner(inner) : failure.InnerException!;

    [Fact]
    public void Get_AllowsAFactoryToAskForAnotherEntry()
    {
        LazyTable<string>? table = null;
        table = LazyTable<string>.Of(3, i => i == 0 ? "zero" : table!.Get(0) + i);

        Assert.Equal("zero2", table.Get(2));
    }

    [Fact]
    public void Get_ForgetsAFailedCreationSoTheEntryCanBeAskedForAgain()
    {
        var attempts = 0;
        var table = LazyTable<string>.Of(1, _ => ++attempts == 1 ? throw new InvalidOperationException("boom") : "ok");

        Assert.Throws<LazyTableException>(() => table.Get(0));
        Assert.Equal("ok", table.Get(0));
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

    [Fact]
    public void Get_NamesThePositionWhenTheFactoryFails()
    {
        var cause = new IOException("disk");
        var table = LazyTable<string>.Of(5, index => index == 3 ? throw cause : "ok");

        var failure = Assert.Throws<LazyTableException>(() => table.Get(3));

        Assert.Equal(3, failure.Position);
        Assert.Equal(5, failure.Size);
        Assert.Equal("The table's entry factory failed at position 3 of 5", failure.Message);
        Assert.Same(cause, failure.InnerException);
        Assert.Equal("ok", table.Get(2));
    }

    [Fact]
    public void Get_DoesNotWrapFatalFailuresOrCancellations()
    {
        Assert.Throws<OutOfMemoryException>(() => LazyTable<string>.Of(1, _ => throw new OutOfMemoryException()).Get(0));
        Assert.Throws<OperationCanceledException>(() => LazyTable<string>.Of(1, _ => throw new OperationCanceledException()).Get(0));
    }

    [Fact]
    public void Get_NamesOnlyTheInnermostTableWhenTablesAreNested()
    {
        var inner = LazyTable<string>.Of(2, _ => throw new IOException("deep"));
        var outer = LazyTable<string>.Of(4, index => inner.Get(index % 2));

        var failure = Assert.Throws<LazyTableException>(() => outer.Get(3));

        Assert.Equal(1, failure.Position);
        Assert.Equal(2, failure.Size);
        Assert.IsType<IOException>(failure.InnerException);
    }

    [Fact]
    public void Dresses_RefusesNull() => Assert.Throws<ArgumentNullException>(() => LazyTableException.Dresses(null!));

    [Fact]
    public void Constructor_RefusesANullCause() => Assert.Throws<ArgumentNullException>(() => new LazyTableException(0, 1, null!));

    [Fact]
    public void Get_NamesTheTableAndItsValidPositions()
    {
        var table = LazyTable<string>.Of(2, i => $"entry {i}");
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => table.Get(2));
        Assert.Contains("A lazy table has no position 2: positions run from 0 to 1.", failure.Message);
        Assert.Contains("A lazy table's size must not be negative, but was -1.", Assert.Throws<ArgumentOutOfRangeException>(() => LazyTable<string>.Of(-1, i => "x")).Message);
    }
}
