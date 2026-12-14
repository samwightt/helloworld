using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class TagCycleTests
{
    [Fact]
    public void TryRead_ReadsTheTagsInOrder()
    {
        Assert.True(TagCycle.TryRead("(a), (b)", out var cycle, out var problem));

        Assert.Null(problem);
        Assert.Equal(["(a)", "(b)"], cycle);
    }

    [Fact]
    public void TryRead_WithAnEmptyEntry_SaysSo()
    {
        Assert.False(TagCycle.TryRead("(a),", out _, out var problem));

        Assert.Equal("--tag-cycle has an empty tag in its list.", problem);
    }

    [Fact]
    public void TryRead_WithAnUnprintableTag_NamesIt()
    {
        Assert.False(TagCycle.TryRead("a\u0007b", out _, out var problem));

        Assert.StartsWith("--tag-cycle cannot use 'a\u0007b': ", problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => TagCycle.TryRead(null!, out _, out _));
}
