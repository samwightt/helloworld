using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Composition.Support;
using Halcyon.Composition;
using Halcyon.Domain.Patterns;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Tests.Composition.Support;

public class OrderedChainTests
{
    private sealed class Chain : OrderedChain<string>
    {
        public Chain(IEnumerable<string> links) : base(links)
        {
        }

        public Chain(Chain<string> checkedLinks) : base(checkedLinks)
        {
        }

        public string Joined() => Fold("", (soFar, link) => soFar + link);

        public Chain Add(string link) => new(Extended(link));

        public TResult FoldWith<TResult>(TResult seed, Func<TResult, string, TResult> step) => Fold(seed, step);
    }

    [Fact]
    public void Fold_VisitsTheLinksFirstToLast() =>
        Assert.Equal("abc", new Chain(["a", "b", "c"]).Joined());

    [Fact]
    public void Fold_WithNoLinksReturnsTheSeed() =>
        Assert.Equal(7, new Chain([]).FoldWith(7, (n, _) => n + 1));

    [Fact]
    public void Extended_AppendsLastAndLeavesTheChainUnchanged()
    {
        var original = new Chain(["a"]);

        var longer = original.Add("b");

        Assert.Equal("a", original.Joined());
        Assert.Equal("ab", longer.Joined());
    }

    [Fact]
    public void Constructor_CopiesTheLinks()
    {
        var source = new List<string> { "a" };
        var chain = new Chain(source);

        source.Add("b");

        Assert.Equal("a", chain.Joined());
    }

    [Fact]
    public void Constructor_RejectsNullLinksAndNullLink()
    {
        Assert.Throws<ArgumentNullException>(() => new Chain((IEnumerable<string>)null!));
        Assert.Throws<ArgumentNullException>(() => new Chain([null!]));
    }

    [Fact]
    public void Extended_RejectsNullLink() =>
        Assert.Throws<ArgumentNullException>(() => new Chain([]).Add(null!));

    [Fact]
    public void DecoratorStackAndStepSequence_AreOrderedChains()
    {
        Assert.IsAssignableFrom<OrderedChain<IApplicationFactoryDecorator>>(DecoratorStack.Empty);
        Assert.IsAssignableFrom<OrderedChain<IProfileStep>>(StepSequence.Empty);
    }

    [Fact]
    public void ConstructorOverChain_TakesOverACheckedChain() =>
        Assert.Equal("xy", new Chain(Chain<string>.Of(["x", "y"])).Joined());

    [Fact]
    public void ConstructorOverChain_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new Chain((Chain<string>)null!));

    [Fact]
    public void Constructor_WithTheSameLinkTwice_ThrowsNamingTheRepeatedType()
    {
        var link = new string("a");

        var error = Assert.Throws<InvalidOperationException>(() => new Chain([link, "b", link]));

        Assert.Equal("An ordered chain may hold each link once. Repeated: String.", error.Message);
    }

    [Fact]
    public void Constructor_WithSeveralRepeatedLinks_NamesEachTypeOnce()
    {
        var text = new string("a");

        var error = Assert.Throws<InvalidOperationException>(
            () => new Chain([text, "b", text, "c", text]));

        Assert.Equal("An ordered chain may hold each link once. Repeated: String.", error.Message);
    }

    [Fact]
    public void Constructor_WithEqualButDistinctLinks_IsAccepted() =>
        Assert.Equal("aa", new Chain([new string("a"), new string("a")]).Joined());

    [Fact]
    public void Extended_WithALinkAlreadyInTheChain_Throws()
    {
        var link = new string("a");
        var chain = new Chain([link]);

        Assert.Throws<InvalidOperationException>(() => chain.Add(link));
    }
}
