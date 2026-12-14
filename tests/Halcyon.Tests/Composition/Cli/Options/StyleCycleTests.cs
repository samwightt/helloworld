using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class StyleCycleTests
{
    [Fact]
    public void TryRead_FindsEachStyleInTheOrderTyped()
    {
        Assert.True(StyleCycle.TryRead("shout, CLASSIC", out var cycle, out var problem));

        Assert.Null(problem);
        Assert.Equal(["!!", "!"], cycle.Select(layout => layout.Terminator));
    }

    [Fact]
    public void TryRead_WithAnEmptyEntry_SaysSo()
    {
        Assert.False(StyleCycle.TryRead("shout,", out _, out var problem));

        Assert.Equal("--style-cycle has an empty style in its list.", problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => StyleCycle.TryRead(null!, out _, out _));
}
