using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Domain.Sources.Decorators;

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

        public Greeting? Reviewed { get; private set; }

        protected override Greeting Review(Greeting? greeting)
        {
            Reviewed = greeting;
            return greeting!;
        }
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

    [Fact]
    public void Next_PassesTheInnerGreetingToReviewAndReturnsItsResult()
    {
        var decorator = new Passing(new Counting());

        var result = decorator.Next();

        Assert.Same(Greeting.HelloWorld, decorator.Reviewed);
        Assert.Same(Greeting.HelloWorld, result);
    }

    [Fact]
    public void Next_IsNotOverridable() =>
        Assert.False(typeof(GreetingSourceDecorator).GetMethod(nameof(IGreetingSource.Next))!.IsVirtual && !typeof(GreetingSourceDecorator).GetMethod(nameof(IGreetingSource.Next))!.IsFinal);
}
