using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class GreetingSourceDecoratorTests
{
    private sealed class Counting : IGreetingSource
    {
        public int Calls { get; private set; }

        public Greeting Next()
        {
            Calls++;
            return Greeting.HelloWorld;
        }
    }

    private sealed class Passing(IGreetingSource inner) : GreetingSourceDecorator(inner)
    {
        public IGreetingSource Wrapped => Inner;

        public override Greeting Next() => Inner.Next();
    }

    [Fact]
    public void Inner_IsTheWrappedSource()
    {
        var inner = new Counting();

        Assert.Same(inner, new Passing(inner).Wrapped);
    }

    [Fact]
    public void Decorator_DelegatesToTheInnerSource()
    {
        var inner = new Counting();

        Assert.Same(Greeting.HelloWorld, new Passing(inner).Next());
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Constructor_RejectsANullInnerSource() =>
        Assert.Throws<ArgumentNullException>(() => new Passing(null!));

    [Fact]
    public void CheckedGreetingSource_IsADecoratorOfItsInner() =>
        Assert.IsAssignableFrom<GreetingSourceDecorator>(CheckedGreetingSource.Over(new Counting()));
}
