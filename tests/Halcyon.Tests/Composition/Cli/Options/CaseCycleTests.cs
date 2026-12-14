using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class CaseCycleTests
{
    [Fact]
    public void TryRead_ReadsEachCaseInOrder()
    {
        Assert.True(CaseCycle.TryRead("upper, lower", out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal(["ADA", "ada"], cycle.Select(rule => rule("Ada")));
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(CaseCycle.TryRead("upper,", out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--case-cycle has an empty case in its list.", problem);
    }

    [Fact]
    public void TryRead_RefusesAnUnknownCase()
    {
        Assert.False(CaseCycle.TryRead("bogus", out _, out var problem));
        Assert.StartsWith("Unknown case 'bogus'.", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CaseCycle.TryRead(null!, out _, out _));
}
