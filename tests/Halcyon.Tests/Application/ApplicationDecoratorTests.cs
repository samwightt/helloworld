using Halcyon.Application.Stacking;
using Halcyon.Application.Failures.Reporting;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application;

public class ApplicationDecoratorTests
{
    private sealed class StubApp(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class Doubling(IApplication inner) : ApplicationDecorator(inner)
    {
        public IApplication Wrapped => Inner;

        public override ExitCode Run() => new(Inner.Run().Value * 2);
    }

    [Fact]
    public void Inner_ExposesTheWrappedApplicationToSubclasses()
    {
        var inner = new StubApp(ExitCode.Success);

        Assert.Same(inner, new Doubling(inner).Wrapped);
    }

    [Fact]
    public void Run_LetsTheSubclassAddBehaviourAroundTheInnerApplication() =>
        Assert.Equal(new ExitCode(14), new Doubling(new StubApp(new ExitCode(7))).Run());

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new Doubling(null!));

    [Fact]
    public void FailureHandlingApplication_IsAnApplicationDecorator() =>
        Assert.IsAssignableFrom<ApplicationDecorator>(
            FailureHandlingApplication.Guard(new StubApp(ExitCode.Success), new ReportingFailurePolicy(new NoReporter())));

    private sealed class NoReporter : IFailureReporter
    {
        public void Report(Exception failure)
        {
        }
    }
}
