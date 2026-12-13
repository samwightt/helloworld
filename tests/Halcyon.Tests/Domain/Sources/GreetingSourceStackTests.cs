using Halcyon.Domain;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Domain.Sources;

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

        Assert.Equal("The greeting source returned no greeting.", failure.Message);
    }

    [Fact]
    public void Safe_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => GreetingSourceStack.Safe(null!));
}
