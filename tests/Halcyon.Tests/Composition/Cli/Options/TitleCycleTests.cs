using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class TitleCycleTests
{
    [Fact]
    public void TryRead_ReadsEachTitleInOrder()
    {
        Assert.True(TitleCycle.TryRead("Dr, Prof", out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Dr", "Prof"], cycle);
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(TitleCycle.TryRead("Dr,", out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--title-cycle has an empty title in its list.", problem);
    }

    [Fact]
    public void TryRead_RefusesATitleThatCannotBePrinted()
    {
        Assert.False(TitleCycle.TryRead("Dr,a\tb", out _, out var problem));
        Assert.StartsWith("--title-cycle cannot use 'a\tb': ", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => TitleCycle.TryRead(null!, out _, out _));
}
