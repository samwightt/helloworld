using Halcyon.Composition.Observation.Observers;
using Halcyon.Composition.Factories;
using Halcyon.Composition.Hosting;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Observation;

public class ApplicationObserverTests
{
    private sealed class RecordingObserver(List<string> log) : IApplicationObserver
    {
        public void Starting() => log.Add("starting");

        public void Finished(ExitCode outcome) => log.Add($"finished:{outcome.Value}");
    }

    private sealed class LoggingApp(List<string> log, Func<ExitCode> run) : IApplication
    {
        public ExitCode Run()
        {
            log.Add("run");
            return run();
        }
    }

    private sealed class Factory(List<string> log, Func<ExitCode> run) : IApplicationFactory
    {
        public IApplication Create()
        {
            log.Add("create");
            return new LoggingApp(log, run);
        }
    }

    [Fact]
    public void Run_TellsTheObserverAroundTheRunInOrder()
    {
        var log = new List<string>();
        var host = new ApplicationHost(new Factory(log, () => new ExitCode(3)), new RecordingObserver(log));

        var code = host.Run();

        Assert.Equal(new ExitCode(3), code);
        Assert.Equal(["create", "starting", "run", "finished:3"], log);
    }

    [Fact]
    public void Run_WhenTheApplicationThrows_DoesNotReportFinished()
    {
        var log = new List<string>();
        var host = new ApplicationHost(new Factory(log, () => throw new InvalidOperationException("boom")), new RecordingObserver(log));

        Assert.Throws<InvalidOperationException>(() => host.Run());
        Assert.Equal(["create", "starting", "run"], log);
    }

    [Fact]
    public void Run_WithoutAnObserver_StillRunsTheApplication()
    {
        var log = new List<string>();

        var code = new ApplicationHost(new Factory(log, () => ExitCode.Success)).Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["create", "run"], log);
    }

    [Fact]
    public void Constructor_RejectsNullObserver() =>
        Assert.Throws<ArgumentNullException>(() => new ApplicationHost(new Factory([], () => ExitCode.Success), null!));

    [Fact]
    public void NullObserver_IsASingletonThatDoesNothing()
    {
        Assert.Same(NullApplicationObserver.Instance, NullApplicationObserver.Instance);

        NullApplicationObserver.Instance.Starting();
        NullApplicationObserver.Instance.Finished(ExitCode.Success);
    }
}
