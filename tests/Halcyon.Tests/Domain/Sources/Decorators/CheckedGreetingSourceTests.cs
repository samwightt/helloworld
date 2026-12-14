using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Domain.Sources.Decorators;

public class CheckedGreetingSourceTests
{
    private sealed class NullReturningSource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    [Fact]
    public void Next_PassesTheWrappedGreetingThrough()
    {
        var greeting = Salutation.Hello.Greet(new Recipient("Sam"));

        Assert.Same(greeting, CheckedGreetingSource.Over(FixedGreetingSource.Of(greeting)).Next());
    }

    [Fact]
    public void Next_FailsClearlyWhenTheWrappedSourceReturnsNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedGreetingSource.Over(new NullReturningSource()).Next());

        Assert.Contains("no greeting", failure.Message);
    }

    private sealed class DroppingSource(IGreetingSource inner) : Halcyon.Domain.Patterns.Decoration.Decorator<IGreetingSource>(inner), IGreetingSource
    {
        public Greeting Next() => null!;
    }

    [Fact]
    public void Next_OfALoneSource_NamesItAndSaysItReturnedNothingItself()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedGreetingSource.Over(new NullReturningSource()).Next());

        Assert.Contains("The greeting source NullReturningSource returned no greeting. It returned nothing itself.", failure.Message);
    }

    [Fact]
    public void Next_OfAChain_NamesTheChainAndBlamesTheInnermostOrTheDecoratorAboveIt()
    {
        var greeting = Salutation.Hello.Greet(new Recipient("Sam"));
        var chain = CheckedGreetingSource.Over(new DroppingSource(FixedGreetingSource.Of(greeting)));

        var failure = Assert.Throws<InvalidOperationException>(() => chain.Next());

        Assert.Contains("The greeting source DroppingSource > FixedGreetingSource returned no greeting.", failure.Message);
        Assert.Contains("the decorator DroppingSource dropped the greeting.", failure.Message);
    }

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingSource.Over(null!));

    private sealed class EmptyEveryOther : IGreetingSource
    {
        private int _calls;

        public Greeting Next() => ++_calls % 2 == 0 ? Greeting.HelloWorld : null!;
    }

    [Fact]
    public void Next_SaysWhichPullCameBackEmptyAndHowManyEarlierOnesDid()
    {
        var source = CheckedGreetingSource.Over(new EmptyEveryOther());

        var first = Assert.Throws<InvalidOperationException>(() => source.Next());
        source.Next();
        var third = Assert.Throws<InvalidOperationException>(() => source.Next());

        Assert.DoesNotContain("(request", first.Message);
        Assert.EndsWith("(request 3, after 1 earlier failure)", third.Message);
    }
}
