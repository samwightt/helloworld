using Halcyon.Composition.Factories;
using Halcyon.Composition.Hosting;
using Halcyon.Composition.Decoration.Stacking;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition;
using Halcyon.Composition.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

public class CheckedApplicationFactoryTests
{
    private sealed class NullReturningFactory : IApplicationFactory
    {
        public IApplication Create() => null!;
    }

    private sealed class FixedApplication(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class FixedFactory(IApplication application) : IApplicationFactory
    {
        public IApplication Create() => application;
    }

    [Fact]
    public void Create_PassesTheWrappedApplicationThrough()
    {
        var application = new FixedApplication(ExitCode.Success);

        Assert.Same(application, CheckedApplicationFactory.Over(new FixedFactory(application)).Create());
    }

    [Fact]
    public void Create_FailsClearlyWhenTheWrappedFactoryCreatesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedApplicationFactory.Over(new NullReturningFactory()).Create());

        Assert.Contains("no application", failure.Message);
    }

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedApplicationFactory.Over(null!));

    [Fact]
    public void Safe_ChecksTheFactoryItIsGiven()
    {
        var safe = ApplicationFactoryStack.Safe(new NullReturningFactory());

        Assert.Throws<InvalidOperationException>(safe.Create);
    }

    [Fact]
    public void Safe_StillCreatesApplicationsFromAGoodFactory()
    {
        var application = new FixedApplication(ExitCode.Failure);

        Assert.Same(application, ApplicationFactoryStack.Safe(new FixedFactory(application)).Create());
    }

    [Fact]
    public void Safe_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationFactoryStack.Safe(null!));

    [Fact]
    public void Host_FailsClearlyWhenItsFactoryCreatesNothing()
    {
        var host = new ApplicationHost(new NullReturningFactory());

        Assert.Throws<InvalidOperationException>(host.Run);
    }
}
