using HelloWorld.Composition;

namespace HelloWorld.Tests.Composition;

public class OrderedChainTests
{
    private sealed class Chain(IEnumerable<string> links) : OrderedChain<string>(links)
    {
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
        Assert.Throws<ArgumentNullException>(() => new Chain(null!));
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
}
