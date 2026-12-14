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
    public void Blame_OfALoneObject_SaysItDidItItself() =>
        Assert.Equal("It returned nothing itself.", Decorations.Blame(new Leaf(), "returned nothing", "dropped it"));

    [Fact]
    public void Blame_WithOneDecoratorAbove_NamesItAsTheOnlySuspectBesidesTheInnermost() =>
        Assert.Equal(
            "Either Leaf, the innermost, returned nothing or the decorator Wrapper dropped it.",
            Decorations.Blame(Nest(new Leaf(), 1), "returned nothing", "dropped it"));

    [Fact]
    public void Blame_WithSeveralDecoratorsAbove_CountsThemAndNamesTheOutermost() =>
        Assert.Equal(
            "Either Leaf, the innermost, returned nothing or one of the 4 decorators around it (outermost Wrapper) dropped it.",
            Decorations.Blame(Nest(new Leaf(), 4), "returned nothing", "dropped it"));

    [Fact]
    public void Blame_WithAFewDecoratorsAbove_NamesEachOutermostFirst() =>
        Assert.Equal(
            "Either Leaf, the innermost, returned nothing or one of the decorators Wrapper, Wrapper, Wrapper dropped it.",
            Decorations.Blame(Nest(new Leaf(), 3), "returned nothing", "dropped it"));

    [Fact]
    public void Blame_RejectsMissingPhrases()
    {
        Assert.Throws<ArgumentNullException>(() => Decorations.Blame(new Leaf(), null!, "x"));
        Assert.Throws<ArgumentNullException>(() => Decorations.Blame(new Leaf(), "x", null!));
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

    [Fact]
    public void Keeps_JudgesOnlyDecorators()
    {
        var leaf = new Leaf();

        Assert.True(Decorations.Keeps(Nest(leaf, 3), leaf));
        Assert.True(Decorations.Keeps(leaf, new Leaf()));
        Assert.False(Decorations.Keeps(Nest(new Leaf(), 1), leaf));
        Assert.Throws<ArgumentNullException>(() => Decorations.Keeps(null!, leaf));
        Assert.Throws<ArgumentNullException>(() => Decorations.Keeps(leaf, null!));
        Assert.Throws<ArgumentNullException>(() => Decorations.Lost(null!, leaf, leaf, ""));
        Assert.Throws<ArgumentNullException>(() => Decorations.Lost("m", null!, leaf, ""));
        Assert.Throws<ArgumentNullException>(() => Decorations.Lost("m", leaf, null!, ""));
        Assert.Throws<ArgumentNullException>(() => Decorations.Lost("m", leaf, leaf, null!));
    }

    [Fact]
    public void Lost_SaysWhoMadeWhatFromWhatAndAddsTheContext()
    {
        var failure = Decorations.Lost("Maker", Nest(new Leaf(), 2), new Leaf(), "Extra.");

        Assert.Equal("Maker returned a Wrapper ×2 > Leaf that does not wrap what it was given, a Leaf. Extra.", failure.Message);
        Assert.Equal("Maker returned a Leaf that does not wrap what it was given, a Leaf.", Decorations.Lost("Maker", new Leaf(), new Leaf(), string.Empty).Message);
    }

    [Fact]
    public void NullInputs_SayWhatTheDecorationHelperWasDoing()
    {
        var o = new object();
        string Message(Action act) => Assert.Throws<ArgumentNullException>(act).Message;

        Assert.Contains("needs the subject", Message(() => Decorations.Through(null!)));
        Assert.Contains("needs the layer", Message(() => Decorations.Reaches(o, null!)));
        Assert.Contains("what the subject did", Message(() => Decorations.Blame(o, null!, "x")));
        Assert.Contains("layers beneath did", Message(() => Decorations.Blame(o, "x", null!)));
        Assert.Contains("what it made", Message(() => Decorations.Keeps(null!, o)));
        Assert.Contains("what it was given", Message(() => Decorations.Keeps(o, null!)));
        Assert.Contains("maker's name", Message(() => Decorations.Lost(null!, o, o, "")));
        Assert.Contains("what the maker returned", Message(() => Decorations.Lost("m", null!, o, "")));
        Assert.Contains("what the maker was given", Message(() => Decorations.Lost("m", o, null!, "")));
        Assert.Contains("its context", Message(() => Decorations.Lost("m", o, o, null!)));
    }

    [Fact]
    public void Emptied_NamesTheRoleTheInnerObjectAndWhoToBlame()
    {
        var inner = new object();

        var breach = Decorations.Emptied("greeting source", inner, "returned", "greeting", " (request 2)");

        Assert.Equal(
            $"The greeting source {Decorations.Describe(inner)} returned no greeting. {Decorations.Blame(inner, "returned nothing", "dropped the greeting")} (request 2)",
            breach.Message);
    }

    [Fact]
    public void Emptied_CanAddDetailAndNameWhatADecoratorDropped()
    {
        var breach = Decorations.Emptied("policy", Nest(new Leaf(), 1), "answered", "exit code", string.Empty, "for a Foo result", "code");

        Assert.Contains("answered no exit code for a Foo result. ", breach.Message);
        Assert.Contains("dropped the code", breach.Message);
        Assert.DoesNotContain("dropped the exit code", breach.Message);
    }

    [Fact]
    public void Emptied_RefusesMissingOrBlankParts()
    {
        var inner = new object();

        Assert.Equal("inner", Assert.Throws<ArgumentNullException>(() => Decorations.Emptied("x", null!, "made", "y", "")).ParamName);
        Assert.Equal("history", Assert.Throws<ArgumentNullException>(() => Decorations.Emptied("x", inner, "made", "y", null!)).ParamName);
        Assert.Contains("cannot be blank", Assert.Throws<ArgumentException>(() => Decorations.Emptied(" ", inner, "made", "y", "")).Message);
        Assert.Contains("cannot be blank", Assert.Throws<ArgumentException>(() => Decorations.Emptied("x", inner, "", "y", "")).Message);
        Assert.Contains("cannot be blank", Assert.Throws<ArgumentException>(() => Decorations.Emptied("x", inner, "made", "", "")).Message);
    }

    [Theory]
    [InlineData("for a Foo result")]
    [InlineData("  for a Foo result. ")]
    public void Emptied_SpacesAndEndsTheDetailItself(string detail)
    {
        var breach = Decorations.Emptied("policy", new object(), "answered", "code", string.Empty, detail);

        Assert.Contains("answered no code for a Foo result. ", breach.Message);
        Assert.DoesNotContain("..", breach.Message);
    }

    [Fact]
    public void Emptied_IgnoresABlankDetailAndDroppedName()
    {
        var breach = Decorations.Emptied("policy", new object(), "answered", "code", string.Empty, "  ", " ");

        Assert.Contains("answered no code. It answered nothing itself.", breach.Message);
    }
}
