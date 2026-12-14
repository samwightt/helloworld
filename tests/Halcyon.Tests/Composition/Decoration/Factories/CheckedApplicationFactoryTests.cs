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
    public void Create_OfALoneFactory_NamesItAndSaysItCreatedNothingItself()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedApplicationFactory.Over(new NullReturningFactory()).Create());

        Assert.Contains("The application factory NullReturningFactory created no application. It created nothing itself.", failure.Message);
    }

    [Fact]
    public void Create_OfAChain_NamesTheChainAndBlamesTheInnermostOrTheFactoriesAroundIt()
    {
        var chain = CheckedApplicationFactory.Over(CheckedApplicationFactory.Over(new FixedFactory(new FixedApplication(ExitCode.Success))));
        var broken = CheckedApplicationFactory.Over(new DroppingFactory(new FixedFactory(new FixedApplication(ExitCode.Success))));

        Assert.NotNull(chain.Create());
        var failure = Assert.Throws<InvalidOperationException>(() => broken.Create());

        Assert.Contains("DroppingFactory > FixedFactory created no application.", failure.Message);
        Assert.Contains("Either FixedFactory, the innermost, created nothing or the decorator DroppingFactory dropped the application.", failure.Message);
    }

    private sealed class DroppingFactory(IApplicationFactory inner) : Halcyon.Domain.Patterns.Decoration.Decorator<IApplicationFactory>(inner), IApplicationFactory
    {
        public IApplication Create() => null!;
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

    [Fact]
    public void Create_SaysWhichRequestCreatedNothing()
    {
        var factory = CheckedApplicationFactory.Over(new NullReturningFactory());

        Assert.Throws<InvalidOperationException>(() => factory.Create());
        var second = Assert.Throws<InvalidOperationException>(() => factory.Create());

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
