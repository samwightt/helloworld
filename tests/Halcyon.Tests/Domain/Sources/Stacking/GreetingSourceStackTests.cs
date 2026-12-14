using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Domain.Sources.Stacking;

public class GreetingSourceStackTests
{
    private sealed class EmptySource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    private sealed class CountingSource : IGreetingSource
    {
        public int Calls { get; private set; }

        public Greeting Next()
        {
            Calls++;
            return Greeting.HelloWorld;
        }
    }

    private sealed class SelfAskingSource : IGreetingSource
    {
        public IGreetingSource? Safe { get; set; }

        public Greeting Next() => Safe!.Next();
    }

    [Fact]
    public void Safe_WhenTheSourceAsksItselfAgain_ReportsTheLoop()
    {
        var source = new SelfAskingSource();
        var safe = GreetingSourceStack.Safe(source);
        source.Safe = safe;

        var ex = Assert.Throws<InvalidOperationException>(() => safe.Next());

        Assert.Contains("already producing one", ex.Message);
        Assert.EndsWith("[CheckedGreetingSource > SelfAskingSource] Either SelfAskingSource, the innermost, called back into the stack or the decorator CheckedGreetingSource called back into it. The stack beneath has 2 layers. It is being re-entered on the thread that is already running it.", ex.Message);
    }

    [Fact]
    public void Safe_WhenAlreadySafe_ReturnsTheSameSourceInsteadOfLayeringAgain()
    {
        var once = GreetingSourceStack.Safe(Greeting.HelloWorld.ToSource());

        Assert.Same(once, GreetingSourceStack.Safe(once));
    }

    [Fact]
    public void Safe_SuppliesTheSourcesGreeting() =>
        Assert.Equal(Greeting.HelloWorld, GreetingSourceStack.Safe(Greeting.HelloWorld.ToSource()).Next());

    [Fact]
    public void Safe_PullsFromTheSourceEachTime()
    {
        var source = new CountingSource();
        var safe = GreetingSourceStack.Safe(source);

        safe.Next();
        safe.Next();

        Assert.Equal(2, source.Calls);
    }

    [Fact]
    public void Safe_FailsClearlyWhenTheSourceSuppliesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => GreetingSourceStack.Safe(new EmptySource()).Next());

        Assert.Equal("The greeting source EmptySource returned no greeting. It returned nothing itself.", failure.Message);
    }

    [Fact]
    public void Safe_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => GreetingSourceStack.Safe(null!));
}
