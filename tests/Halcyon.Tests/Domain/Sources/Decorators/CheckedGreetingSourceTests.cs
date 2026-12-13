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

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingSource.Over(null!));
}
