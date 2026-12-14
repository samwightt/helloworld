using Halcyon.Composition.Factories;
using Halcyon.Application.Failures.Policies;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Composition.Decoration;
using Halcyon.Domain.Patterns.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

public class WrappingApplicationFactoryTests
{
    private sealed class App(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class CountingFactory : IApplicationFactory
    {
        public int Created { get; private set; }

        public IApplication Create()
        {
            Created++;
            return new App(new ExitCode(Created));
        }
    }

    private sealed class Doubling(IApplicationFactory inner) : WrappingApplicationFactory(inner)
    {
        protected override IApplication Wrap(IApplication application) => new App(new ExitCode(application.Run().Value * 2));
    }

    [Fact]
    public void Create_WrapsTheApplicationTheInnerFactoryCreated()
    {
        var factory = new Doubling(new CountingFactory());

        Assert.Equal(new ExitCode(2), factory.Create().Run());
        Assert.Equal(new ExitCode(4), factory.Create().Run());
    }

    [Fact]
    public void Create_CreatesExactlyOneInnerApplicationPerCall()
    {
        var inner = new CountingFactory();
        var factory = new Doubling(inner);

        factory.Create();
        factory.Create();

        Assert.Equal(2, inner.Created);
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new Doubling(null!));

    [Fact]
    public void FailureHandlingApplicationFactory_IsAWrappingFactory() =>
        Assert.IsAssignableFrom<WrappingApplicationFactory>(
            new FailureHandlingApplicationFactory(new CountingFactory(), new NoPolicy()));

    private sealed class NoPolicy : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => ExitCode.Failure;
    }

    private sealed class Wrapper(IApplication inner) : ApplicationWrapperBase(inner)
    {
    }

    private abstract class ApplicationWrapperBase(IApplication inner) : Decorator<IApplication>(inner), IApplication
    {
        public ExitCode Run() => Inner.Run();
    }

    private sealed class Keeping(IApplicationFactory inner) : WrappingApplicationFactory(inner)
    {
        protected override IApplication Wrap(IApplication application) => new Wrapper(application);
    }

    private sealed class Dropping(IApplicationFactory inner) : WrappingApplicationFactory(inner)
    {
        protected override IApplication Wrap(IApplication application) => new Wrapper(new App(ExitCode.Success));
    }

    private sealed class Replacing(IApplicationFactory inner) : WrappingApplicationFactory(inner)
    {
        protected override IApplication Wrap(IApplication application) => new App(ExitCode.Failure);
    }

    [Fact]
    public void Create_AcceptsAWrapperThatContainsTheApplication() =>
        Assert.Equal(new ExitCode(1), new Keeping(new CountingFactory()).Create().Run());

    [Fact]
    public void Create_RefusesAWrapperThatDropsTheApplicationItWasGiven()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => new Dropping(new CountingFactory()).Create());

        Assert.Equal("Dropping returned a Wrapper > App that does not wrap what it was given, a App.", failure.Message);
    }

    [Fact]
    public void Create_DoesNotJudgeAWrapperThatIsNotADecorator() =>
        Assert.Equal(ExitCode.Failure, new Replacing(new CountingFactory()).Create().Run());

    [Fact]
    public void TheFactoryIsAlsoADecoratorOfItsInnerFactory()
    {
        var inner = new CountingFactory();

        Assert.Same(inner, ((IWrapping)new Keeping(inner)).Wrapped);
        Assert.Throws<ArgumentNullException>(() => new Keeping(null!));
    }
}
