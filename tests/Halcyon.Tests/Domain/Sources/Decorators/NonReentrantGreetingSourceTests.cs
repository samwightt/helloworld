using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Domain.Sources.Decorators;

namespace Halcyon.Tests.Domain.Sources.Decorators;

public class NonReentrantGreetingSourceTests
{
    private sealed class FuncSource(Func<Greeting> work) : IGreetingSource
    {
        public Greeting Next() => work();
    }

    [Fact]
    public void Next_SequentialRequestsAreEachServed()
    {
        var source = NonReentrantGreetingSource.Over(Greeting.HelloWorld.ToSource());

        Assert.Equal(Greeting.HelloWorld, source.Next());
        Assert.Equal(Greeting.HelloWorld, source.Next());
    }

    [Fact]
    public void Next_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var source = NonReentrantGreetingSource.Over(new FuncSource(() => fail ? throw new IOException("x") : Greeting.HelloWorld));

        Assert.Throws<IOException>(() => source.Next());
        fail = false;

        Assert.Equal(Greeting.HelloWorld, source.Next());
    }

    [Fact]
    public void Over_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingSource.Over(null!));
}
