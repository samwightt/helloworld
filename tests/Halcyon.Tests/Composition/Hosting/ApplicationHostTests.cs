using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Observation.Observers;
using Halcyon.Composition.Factories;
using Halcyon.Composition.Hosting;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Hosting;

public class ApplicationHostTests
{
    private sealed class FixedApplication(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class CountingFactory(ExitCode code) : IApplicationFactory
    {
        public int Created { get; private set; }

        public IApplication Create()
        {
            Created++;
            return new FixedApplication(code);
        }
    }

    [Fact]
    public void Run_ReturnsTheCreatedApplicationsExitCode() =>
        Assert.Equal(new ExitCode(7), new ApplicationHost(new CountingFactory(new ExitCode(7))).Run());

    [Fact]
    public void Observing_KeepsCreatingThroughTheSameFactoryOncePerRun()
    {
        var factory = new CountingFactory(ExitCode.Success);
        var host = new ApplicationHost(factory).Observing(CompositeApplicationObserver.Silent()).Observing(NullApplicationObserver.Instance);

        host.Run();

        Assert.Equal(1, factory.Created);
    }

    [Fact]
    public void Run_BuildsAFreshApplicationEachTime()
    {
        var factory = new CountingFactory(ExitCode.Success);
        var host = new ApplicationHost(factory);

        host.Run();
        host.Run();

        Assert.Equal(2, factory.Created);
    }

    [Fact]
    public void Prepare_BuildsAnApplicationWithoutRunningIt()
    {
        var factory = new CountingFactory(new ExitCode(9));
        var host = new ApplicationHost(factory);

        var app = host.Prepare();

        Assert.Equal(1, factory.Created);
        Assert.Equal(new ExitCode(9), app.Run());
        Assert.Equal(1, factory.Created);
    }

    [Fact]
    public void Prepare_ReturnsAFreshApplicationEachTime()
    {
        var host = new ApplicationHost(new CountingFactory(ExitCode.Success));

        Assert.NotSame(host.Prepare(), host.Prepare());
    }

    [Fact]
    public void Constructor_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => new ApplicationHost(null!));

    [Fact]
    public void Console_BuildsAHostOverTheStandardApplication() =>
        Assert.NotNull(ApplicationHost.Console());

    private sealed class RecordingObserver : IApplicationObserver
    {
        public List<string> Events { get; } = [];

        public void Starting() => Events.Add("starting");

        public void Finished(ExitCode outcome) => Events.Add($"finished {outcome.Value}");
    }

    [Fact]
    public void PrepareObserved_NotifiesTheObserverOnlyWhenTheApplicationRuns()
    {
        var observer = new RecordingObserver();
        var host = new ApplicationHost(new CountingFactory(new ExitCode(3)), observer);

        var app = host.PrepareObserved();
        Assert.Empty(observer.Events);

        Assert.Equal(new ExitCode(3), app.Run());
        Assert.Equal(["starting", "finished 3"], observer.Events);
    }

    [Fact]
    public void Observing_ReplacesTheObserverAndKeepsTheFactoryWithoutChangingTheOriginal()
    {
        var factory = new CountingFactory(new ExitCode(5));
        var original = new RecordingObserver();
        var replacement = new RecordingObserver();
        var host = new ApplicationHost(factory, original);

        var changed = host.Observing(replacement);

        Assert.Equal(new ExitCode(5), changed.Run());
        Assert.Equal(["starting", "finished 5"], replacement.Events);
        Assert.Empty(original.Events);
        Assert.Equal(1, factory.Created);
    }

    [Fact]
    public void Observing_RejectsNullObserver() =>
        Assert.Throws<ArgumentNullException>(() => new ApplicationHost(new CountingFactory(ExitCode.Success)).Observing(null!));

    [Fact]
    public void NullArguments_SayWhatIsMissing()
    {
        var factory = Assert.Throws<ArgumentNullException>(() => new ApplicationHost(null!));
        var observer = Assert.Throws<ArgumentNullException>(() => new ApplicationHost(new CountingFactory(ExitCode.Success)).Observing(null!));

        Assert.Equal("factory", factory.ParamName);
        Assert.Equal("observer", observer.ParamName);
        Assert.Contains("needs an observer to tell about runs", observer.Message);
    }
}
