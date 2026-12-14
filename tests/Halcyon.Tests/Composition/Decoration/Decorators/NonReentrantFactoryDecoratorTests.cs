using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Composition.Decoration.Stacking;

namespace Halcyon.Tests.Composition.Decoration.Decorators;

public class NonReentrantFactoryDecoratorTests
{
    private sealed class FixedFactory : IApplicationFactory
    {
        public IApplication Create() => new FixedApplication();
    }

    private sealed class FixedApplication : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class FuncDecorator(Func<IApplicationFactory, IApplicationFactory> work) : IApplicationFactoryDecorator
    {
        public IApplicationFactory Decorate(IApplicationFactory inner) => work(inner);
    }

    [Fact]
    public void Decorate_ServesSequentialRequests()
    {
        var decorator = NonReentrantFactoryDecorator.Over(new FuncDecorator(f => f));
        var factory = new FixedFactory();

        Assert.Same(factory, decorator.Decorate(factory));
        Assert.Same(factory, decorator.Decorate(factory));
    }

    [Fact]
    public void Decorate_WhenDecoratingDecoratesAgain_NamesTheLoop()
    {
        NonReentrantFactoryDecorator? decorator = null;
        decorator = NonReentrantFactoryDecorator.Over(new FuncDecorator(f => decorator!.Decorate(f)));

        var ex = Assert.Throws<InvalidOperationException>(() => decorator.Decorate(new FixedFactory()));

        Assert.Contains("already decorating", ex.Message);
    }

    [Fact]
    public void Decorate_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var decorator = NonReentrantFactoryDecorator.Over(new FuncDecorator(f => fail ? throw new IOException("x") : f));
        var factory = new FixedFactory();

        Assert.Throws<IOException>(() => decorator.Decorate(factory));
        fail = false;

        Assert.Same(factory, decorator.Decorate(factory));
    }

    [Fact]
    public void Stack_Safe_PutsTheGuardOutermost_AndIsIdempotent()
    {
        var once = FactoryDecoratorStack.Safe(new FuncDecorator(f => f));

        Assert.IsType<NonReentrantFactoryDecorator>(once);
        Assert.Same(once, FactoryDecoratorStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullDecorator() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantFactoryDecorator.Over(null!));
}
