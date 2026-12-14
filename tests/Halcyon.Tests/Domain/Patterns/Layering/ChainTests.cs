using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Tests.Domain.Patterns.Layering;

public class ChainTests
{
    [Fact]
    public void Fold_ThreadsTheValueThroughTheLinksInOrder() =>
        Assert.Equal("seed-a-b-c", Chain<string>.Of(["a", "b", "c"]).Fold("seed", (value, link) => $"{value}-{link}"));

    [Fact]
    public void Fold_OfAnEmptyChainReturnsTheSeed() =>
        Assert.Equal("seed", Chain<string>.Of([]).Fold("seed", (value, link) => value + link));

    [Fact]
    public void Fold_RejectsANullStep() =>
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(["a"]).Fold("seed", null!));

    [Fact]
    public void Then_AddsALinkAtTheEndAndLeavesTheOriginalAlone()
    {
        var original = Chain<string>.Of(["a"]);

        var grown = original.Then("b");

        Assert.Equal(["a", "b"], grown.Links);
        Assert.Equal(["a"], original.Links);
    }

    [Fact]
    public void Then_RejectsANullLink() => Assert.Throws<ArgumentNullException>(() => Chain<string>.Of([]).Then(null!));

    [Fact]
    public void Of_CopiesTheSequenceSoLaterChangesDoNotReachTheChain()
    {
        var source = new List<string> { "a" };
        var chain = Chain<string>.Of(source);

        source.Add("b");

        Assert.Equal(["a"], chain.Links);
    }

    [Fact]
    public void Of_RejectsANullSequenceOrElement()
    {
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(null!));
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(new List<string?> { "a", null }!));
    }

    private class Tag(string name)
    {
        public string Name { get; } = name;
    }

    [Fact]
    public void Wrapped_AppliesEveryLinkInOrder()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        var result = chain.Wrapped(new Tag("seed"), static (subject, link) => link == "b" ? new LoudTag($"{subject.Name}-{link}") : new Tag($"{subject.Name}-{link}"));

        Assert.Equal("seed-a-b", result.Name);
        Assert.IsType<LoudTag>(result);
    }

    [Fact]
    public void Wrapped_OfAnEmptyChain_ReturnsTheSeedItself()
    {
        var seed = new Tag("seed");

        Assert.Same(seed, Chain<string>.Of([]).Wrapped(seed, static (subject, link) => new Tag(link)));
    }

    [Fact]
    public void Wrapped_HandsEveryLinkTheContext()
    {
        var result = Chain<string>.Of(["a", "b"]).Wrapped(new Tag("x"), "ctx", static (subject, link, context) => new Tag($"{subject.Name}{link}{context}"));

        Assert.Equal("xactxbctx", result.Name);
    }

    [Fact]
    public void Wrapped_WhenALinkReturnsNothing_NamesItsPositionAndType()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        var error = Assert.Throws<InvalidOperationException>(
            () => chain.Wrapped(new Tag("seed"), static (subject, link) => link == "b" ? null : subject));

        Assert.StartsWith("Layer 2 of 2 (String) returned nothing. Stack: String > String (2nd).", error.Message);
    }

    [Fact]
    public void Wrapped_RejectsNullArguments()
    {
        var chain = Chain<string>.Of(["a"]);

        Assert.Throws<ArgumentNullException>(() => chain.Wrapped<Tag>(null!, static (subject, link) => subject));
        Assert.Throws<ArgumentNullException>(() => chain.Wrapped(new Tag("x"), (Func<Tag, string, Tag?>)null!));
    }

    [Fact]
    public void Repeated_FindsEveryLinkThatOccursAgainByIdentity_OnceEach()
    {
        var first = new Tag("x");
        var second = new Tag("y");

        var repeated = Chain<Tag>.Of([first, second, first, second, first]).Repeated();

        Assert.Equal([first, second], repeated);
    }

    [Fact]
    public void Repeated_IgnoresEqualButDistinctInstances() =>
        Assert.Empty(Chain<Tag>.Of([new Tag("x"), new Tag("x")]).Repeated());

    [Fact]
    public void Repeated_OfAnEmptyChain_IsEmpty() => Assert.Empty(Chain<Tag>.Of([]).Repeated());

    [Fact]
    public void Wrapped_NamesEveryRepeatedLinkAndItsPositions()
    {
        var a = new Tag("a");
        var b = new Tag("b");

        var error = Assert.Throws<InvalidOperationException>(
            () => Chain<Tag>.Of([a, b, a, b]).Wrapped(new Tag("seed"), static (subject, link) => subject));

        Assert.Equal("Layer Tag is in the stack at positions 1 and 3. Layer Tag is in the stack at positions 2 and 4.", error.Message);
    }

    [Fact]
    public void Wrapped_WhenTheSameLinkIsInTheChainTwice_RefusesBeforeWrappingAnything()
    {
        var link = new Tag("x");
        var calls = 0;

        var error = Assert.Throws<InvalidOperationException>(() =>
            Chain<Tag>.Of([link, link]).Wrapped(new Tag("seed"), (subject, _) =>
            {
                calls++;
                return subject;
            }));

        Assert.Equal("Layer Tag is in the stack at positions 1 and 2.", error.Message);
        Assert.Equal(0, calls);
    }

    [Fact]
    public void WrappedOnce_WrapsASubjectThatIsNotYetOutermost()
    {
        var result = Chain<string>.Of(["a", "b"]).WrappedOnce<Tag, LoudTag>(new Tag("seed"), static (subject, link) => link == "b" ? new LoudTag($"{subject.Name}-{link}") : new Tag($"{subject.Name}-{link}"));

        Assert.Equal("seed-a-b", result.Name);
        Assert.IsType<LoudTag>(result);
    }

    [Fact]
    public void WrappedOnce_ReturnsASubjectThatIsAlreadyOutermostUntouched()
    {
        var done = new LoudTag("done");
        var calls = 0;

        var result = Chain<string>.Of(["a"]).WrappedOnce<Tag, LoudTag>(done, (subject, link) => { calls++; return subject; });

        Assert.Same(done, result);
        Assert.Equal(0, calls);
    }

    [Fact]
    public void WrappedOnce_RejectsANullSeed() =>
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(["a"]).WrappedOnce<Tag, LoudTag>(null!, static (subject, link) => subject));

    private sealed class LoudTag(string name) : Tag(name);

    [Fact]
    public void RequireOutside_ReturnsTheSameChainWhenTheOrderHolds()
    {
        var chain = Chain<string>.Of(["inner", "middle", "outer"]);

        Assert.Same(chain, chain.RequireOutside("outer", "inner", "because"));
    }

    [Fact]
    public void RequireOutside_SaysWhenALinkIsNotInTheChainAtAll()
    {
        var chain = Chain<string>.Of(["inner"]);

        var failure = Assert.Throws<InvalidOperationException>(() => chain.RequireOutside("outer", "inner", "why"));

        Assert.Contains("String is not in the chain and String is layer 1 of 1.", failure.Message);
    }

    [Fact]
    public void RequireOutside_RefusesAnOuterLinkThatIsInside()
    {
        var chain = Chain<string>.Of(["outer", "inner"]);

        var failure = Assert.Throws<InvalidOperationException>(() => chain.RequireOutside("outer", "inner", "locks guard guards"));

        Assert.Equal("String must be outside String: locks guard guards String is layer 1 of 2 and String is layer 2 of 2. Stack: String > String (2nd).", failure.Message);
    }

    [Fact]
    public void RequireOutside_RefusesAMissingLinkOnEitherSide()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        Assert.Throws<InvalidOperationException>(() => chain.RequireOutside("zzz", "a", "why"));
        Assert.Throws<InvalidOperationException>(() => chain.RequireOutside("b", "zzz", "why"));
    }

    [Fact]
    public void RequireOutside_RefusesALinkComparedWithItself()
    {
        var chain = Chain<string>.Of(["a"]);

        Assert.Throws<ArgumentException>(() => chain.RequireOutside("a", "a", "why"));
    }

    [Fact]
    public void RequireOutside_RejectsNulls()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        Assert.Throws<ArgumentNullException>(() => chain.RequireOutside(null!, "a", "why"));
        Assert.Throws<ArgumentNullException>(() => chain.RequireOutside("b", null!, "why"));
        Assert.Throws<ArgumentNullException>(() => chain.RequireOutside("b", "a", null!));
    }

    [Fact]
    public void WrappedOnce_RefusesAChainWhoseLastLinkDoesNotMakeTheMarkingType()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        var failure = Assert.Throws<InvalidOperationException>(() =>
            chain.WrappedOnce<object, string>(new object(), (subject, link) => link == "b" ? new object() : "first"));

        Assert.Contains("marks a subject as already wrapped", failure.Message);
        Assert.Contains("not the String", failure.Message);
    }

    [Fact]
    public void Describe_ListsTheLinksInnermostFirst() =>
        Assert.Equal("String > String (2nd) > String (3rd)", Chain<string>.Of(["a", "b", "c"]).Describe());

    [Fact]
    public void Describe_NumbersRepeatedNamesIncludingTheTeens()
    {
        var described = Chain<string>.Of(Enumerable.Repeat("x", 13).ToArray()).Describe();

        Assert.EndsWith("String (11th) > String (12th) > String (13th)", described);
        Assert.Contains("String (2nd) > String (3rd) > String (4th)", described);
    }

    [Fact]
    public void Describe_KeepsDifferentNamesApartAndUnnumbered() =>
        Assert.Equal("String > String (2nd)", Chain<string>.Of(["a", "b"]).Describe());

    [Fact]
    public void Describe_OfAnEmptyChainSaysSo() =>
        Assert.Equal("no layers", Chain<string>.Of([]).Describe());

    [Fact]
    public void WrappedOnce_AFailureShowsTheWholeStack()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        var failure = Assert.Throws<InvalidOperationException>(() =>
            chain.WrappedOnce<object, string>(new object(), (subject, link) => new object()));

        Assert.EndsWith("Stack: String > String (2nd).", failure.Message);
    }

    [Fact]
    public void Wrapped_NamesTheLayerThatThrew()
    {
        var chain = Chain<string>.Of(["a", "b", "c"]);

        var failure = Assert.Throws<LayerFailure>(() =>
            chain.Wrapped(new Tag("seed"), static (subject, link) => link == "b" ? throw new ArgumentException("bad\nlayer") : subject));

        Assert.Equal(2, failure.Position);
        Assert.Equal(3, failure.Layers);
        Assert.IsType<ArgumentException>(failure.InnerException);
        Assert.StartsWith("Layer 2 of 3 (String) failed: bad layer", failure.Message);
        Assert.Contains("Stack:", failure.Message);
        Assert.Equal("Tag", failure.Built);
        Assert.Contains("Built so far: Tag. Stack:", failure.Message);
        Assert.DoesNotContain('\n', failure.Message);
    }

    [Fact]
    public void Wrapped_DoesNotWrapAFailureTwice()
    {
        var chain = Chain<string>.Of(["a", "b"]);

        var failure = Assert.Throws<LayerFailure>(() =>
            chain.Wrapped(new Tag("seed"), static (subject, link) => link == "a" ? throw new LayerFailure(9, 9, "X", "Y", "Z", new Exception("q")) : subject));

        Assert.Equal(9, failure.Position);
    }

    [Fact]
    public void Wrapped_LetsFatalFailuresThroughUntouched() =>
        Assert.Throws<OutOfMemoryException>(() =>
            Chain<string>.Of(["a"]).Wrapped(new Tag("seed"), static (subject, link) => throw new OutOfMemoryException()));

    [Fact]
    public void LayerFailure_NamesTheExceptionWhenItsMessageIsBlankAndCutsLongOnes()
    {
        var blank = new LayerFailure(1, 1, "L", "S", "B", new InvalidOperationException(" "));
        var longer = new LayerFailure(1, 1, "L", "S", "B", new Exception(new string('z', 400)));

        Assert.Contains("failed: InvalidOperationException Built so far: B. Stack: S.", blank.Message);
        Assert.Contains("…", longer.Message);
        Assert.True(longer.Message.Length < 230);
    }

    [Fact]
    public void Of_AcceptsExactlyTheMostLayersAndRefusesOneMore()
    {
        var names = Enumerable.Range(1, Chain<string>.MostLayers + 1).Select(i => $"L{i}").ToList();

        var full = Chain<string>.Of(names.Take(Chain<string>.MostLayers));
        var tooMany = Assert.Throws<InvalidOperationException>(() => full.Then("L17"));

        Assert.Equal(16, full.Links.Count);
        Assert.Contains("at most 16 layers, but this one has 17", tooMany.Message);
        Assert.Contains("from String to String", tooMany.Message);
    }

    [Fact]
    public void InnermostAndOutermost_AreTheEndsOfTheChainOrNullWhenEmpty()
    {
        var chain = Chain<string>.Of(["in", "mid", "out"]);

        Assert.Equal("in", chain.Innermost);
        Assert.Equal("out", chain.Outermost);
        Assert.Null(Chain<string>.Of([]).Innermost);
        Assert.Null(Chain<string>.Of([]).Outermost);
    }

    [Fact]
    public void Describe_ListsAStackOfTheLongestListingInFull()
    {
        var names = Enumerable.Range(1, Chain<string>.LongestListing).Select(i => $"L{i}").ToList();

        Assert.DoesNotContain("more", Chain<string>.Of(names).Describe());
    }

    [Fact]
    public void Describe_LeavesOutTheMiddleOfADeeperStack()
    {
        var chain = Chain<string>.Of(Enumerable.Range(1, 14).Select(i => $"L{i}"));

        var text = chain.Describe();

        Assert.Contains("… (6 more) …", text);
        Assert.Equal(1 + 4 + 4, text.Split(" > ").Length);
    }

    [Theory]
    [InlineData(1, 3, "Layer 1 of 3 innermost (L)")]
    [InlineData(2, 3, "Layer 2 of 3 (L)")]
    [InlineData(3, 3, "Layer 3 of 3 outermost (L)")]
    [InlineData(1, 1, "Layer 1 of 1 (L)")]
    public void LayerFailure_MarksTheEndsOfTheStack(int position, int layers, string expected) =>
        Assert.StartsWith(expected, new LayerFailure(position, layers, "L", "S", "B", new Exception("x")).Message);

    private interface INode;

    private sealed class Leaf : INode;

    private sealed class Wrapper(INode inner) : Decorator<INode>(inner), INode
    {
        public INode Under => Inner;
    }

    private static INode Apply(INode seed, Func<INode, string, INode> wrap) =>
        Chain<string>.Of(["a"]).Wrapped(seed, (subject, link) => wrap(subject, link));

    [Fact]
    public void Wrapped_AcceptsALayerThatWrapsWhatItWasGiven()
    {
        var seed = new Leaf();

        var result = (Wrapper)Apply(seed, (subject, _) => new Wrapper(subject));

        Assert.Same(seed, result.Under);
    }

    [Fact]
    public void Wrapped_AcceptsLayersThatAddSeveralDecoratorsOverTheSubject()
    {
        var seed = new Leaf();

        var result = Apply(seed, (subject, _) => new Wrapper(new Wrapper(subject)));

        Assert.IsType<Wrapper>(result);
    }

    [Fact]
    public void Wrapped_AcceptsALayerThatReturnsTheSubjectOrAnUnrelatedNonDecorator()
    {
        var seed = new Leaf();

        Assert.Same(seed, Apply(seed, (subject, _) => subject));
        Assert.IsType<Leaf>(Apply(seed, (_, _) => new Leaf()));
    }

    [Fact]
    public void Wrapped_RefusesADecoratorThatWrapsSomethingElse()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Apply(new Leaf(), (_, _) => new Wrapper(new Leaf())));

        Assert.Contains("Layer 1 of 1 (String) returned a Wrapper > Leaf that does not wrap what it was given, a Leaf.", failure.Message);
    }

    [Fact]
    public void Wrapped_RefusesADecoratorWhoseChainNeverReachesTheSubject()
    {
        Assert.Throws<InvalidOperationException>(() => Apply(new Leaf(), (_, _) => new Wrapper(new Wrapper(new Leaf()))));
    }

    [Fact]
    public void Wrapped_RefusesAnImplausiblyDeepNestingOfTheSubject()
    {
        Assert.Throws<InvalidOperationException>(() => Apply(new Leaf(), (subject, _) =>
        {
            INode nested = subject;
            for (var i = 0; i < 20; i++)
            {
                nested = new Wrapper(nested);
            }

            return nested;
        }));
    }

    [Fact]
    public void Wrapped_ALayerFailingAfterOthersHaveWrapped_SaysWhatHadBeenBuilt()
    {
        var chain = Chain<string>.Of(["a", "b", "c"]);

        var failure = Assert.Throws<LayerFailure>(() =>
            chain.Wrapped<INode>(new Leaf(), (subject, link) => link == "c" ? throw new InvalidOperationException("late") : new Wrapper(subject)));

        Assert.Equal("Wrapper ×2 > Leaf", failure.Built);
        Assert.Equal(3, failure.Position);
        Assert.Contains("Built so far: Wrapper ×2 > Leaf.", failure.Message);
    }

    [Fact]
    public void NullArguments_SayWhatTheChainNeeded()
    {
        var chain = Chain<string>.Of(["a", "b"]);
        string Message(Action act) => Assert.Throws<ArgumentNullException>(act).Message;

        Assert.Contains("needs the layer that must be outside", Message(() => chain.RequireOutside(null!, "a", "why")));
        Assert.Contains("needs the layer that must be inside", Message(() => chain.RequireOutside("b", null!, "why")));
        Assert.Contains("needs the reason it exists", Message(() => chain.RequireOutside("b", "a", null!)));
        Assert.Contains("cannot wrap a missing subject", Message(() => chain.Wrapped<Tag>(null!, static (subject, link) => subject)));
        Assert.Contains("without a function to wrap it with", Message(() => chain.Wrapped(new Tag("x"), (Func<Tag, string, Tag?>)null!)));
        Assert.Contains("without the subject to wrap", Message(() => chain.WrappedOnce<Tag, LoudTag>(null!, static (subject, link) => subject)));
    }
}
