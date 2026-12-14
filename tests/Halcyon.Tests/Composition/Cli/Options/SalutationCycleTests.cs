using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class SalutationCycleTests
{
    [Fact]
    public void TryRead_ReadsEachEntryInOrder()
    {
        Assert.True(SalutationCycle.TryRead("Hi, Yo ,Hey", text => text.ToUpperInvariant(), out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["HI", "YO", "HEY"], cycle.Select(salutation => salutation.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(SalutationCycle.TryRead("Hi,", text => text, out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--salutation-cycle has an empty entry in its list.", problem);
    }

    [Fact]
    public void TryRead_RefusesWordsThatCannotOpenAGreeting()
    {
        Assert.False(SalutationCycle.TryRead("Hi,Bad\tword", text => text, out _, out var problem));
        Assert.StartsWith("--salutation-cycle cannot use 'Bad\tword':", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => SalutationCycle.TryRead(null!, t => t, out _, out _));
        Assert.Throws<ArgumentNullException>(() => SalutationCycle.TryRead("Hi", null!, out _, out _));
    }
}
