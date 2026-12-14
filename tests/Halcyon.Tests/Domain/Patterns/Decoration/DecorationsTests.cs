using Halcyon.Domain.Patterns.Decoration;

namespace Halcyon.Tests.Domain.Patterns.Decoration;

public class DecorationsTests
{
    private interface INode;

    private sealed class Leaf : INode;

    private sealed class Wrapper(INode inner) : Decorator<INode>(inner), INode;

    private static INode Nest(INode core, int times)
    {
        var node = core;
        for (var i = 0; i < times; i++)
        {
            node = new Wrapper(node);
        }

        return node;
    }

    [Fact]
    public void Through_ListsTheObjectAndEverythingItWrapsOutermostFirst()
    {
        var leaf = new Leaf();
        var inner = new Wrapper(leaf);
        var outer = new Wrapper(inner);

        Assert.Equal([outer, inner, leaf], Decorations.Through(outer));
    }

    [Fact]
    public void Through_OfAnUndecoratedObjectIsJustThatObject()
    {
        var leaf = new Leaf();

        Assert.Equal([leaf], Decorations.Through(leaf));
    }

    [Fact]
    public void Through_StopsAtTheMostNesting() =>
        Assert.Equal(Decorations.MostNesting, Decorations.Through(Nest(new Leaf(), 40)).Count);

    [Fact]
    public void Reaches_FindsTheCoreByIdentityAtAnyDepthWithinTheLimit()
    {
        var leaf = new Leaf();

        Assert.True(Decorations.Reaches(Nest(leaf, 5), leaf));
        Assert.True(Decorations.Reaches(leaf, leaf));
        Assert.False(Decorations.Reaches(Nest(leaf, 5), new Leaf()));
        Assert.False(Decorations.Reaches(Nest(leaf, Decorations.MostNesting + 3), leaf));
    }

    [Fact]
    public void Describe_NamesTheTypesOutermostFirstAndCountsRuns() =>
        Assert.Equal("Wrapper ×2 > Leaf", Decorations.Describe(Nest(new Leaf(), 2)));

    [Fact]
    public void Describe_WritesASingleLayerWithoutACount() =>
        Assert.Equal("Wrapper > Leaf", Decorations.Describe(Nest(new Leaf(), 1)));

    [Fact]
    public void Describe_KeepsSeparateRunsSeparate() =>
        Assert.Equal("Wrapper > Other > Wrapper ×2 > Leaf", Decorations.Describe(new Wrapper(new Other(Nest(new Leaf(), 2)))));

    private sealed class Other(INode inner) : Decorator<INode>(inner), INode;

    [Fact]
    public void Describe_MarksAListThatWasCut() =>
        Assert.Equal("Wrapper ×16 > …", Decorations.Describe(Nest(new Leaf(), 40)));

    [Fact]
    public void Describe_DoesNotMarkAListThatEndsExactlyAtTheLimitWithACore() =>
        Assert.Equal("Wrapper ×15 > Leaf", Decorations.Describe(Nest(new Leaf(), Decorations.MostNesting - 1)));

    [Fact]
    public void Members_RefuseNull()
    {
        Assert.Throws<ArgumentNullException>(() => Decorations.Through(null!));
        Assert.Throws<ArgumentNullException>(() => Decorations.Reaches(new Leaf(), null!));
        Assert.Throws<ArgumentNullException>(() => Decorations.Describe(null!));
    }
}
