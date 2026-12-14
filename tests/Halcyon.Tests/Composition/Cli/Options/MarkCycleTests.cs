using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class MarkCycleTests
{
    [Fact]
    public void TryRead_ReadsTheMarksInOrder()
    {
        Assert.True(MarkCycle.TryRead("*, +,>>", out var cycle, out var problem));

        Assert.Null(problem);
        Assert.Equal(["*", "+", ">>"], cycle);
    }

    [Fact]
    public void TryRead_WithAnEmptyEntry_SaysSo()
    {
        Assert.False(MarkCycle.TryRead("*,", out _, out var problem));

        Assert.Equal("--mark-cycle has an empty mark in its list.", problem);
    }

    [Fact]
    public void TryRead_WithAnUnprintableMark_NamesIt()
    {
        Assert.False(MarkCycle.TryRead("a\u0007b", out _, out var problem));

        Assert.StartsWith("--mark-cycle cannot use 'a\u0007b': ", problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => MarkCycle.TryRead(null!, out _, out _));
}
