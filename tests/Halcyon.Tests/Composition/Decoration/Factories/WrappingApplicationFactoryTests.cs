using Halcyon.Composition.Factories;
using Halcyon.Application.Failures.Policies;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Composition.Decoration;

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
}
