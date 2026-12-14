using Halcyon.Composition.Observation.Running;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition;
using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Observation;

public class ObservedRunTests
{
    private sealed class LoggingObserver(List<string> log) : IApplicationObserver
    {
        public void Starting() => log.Add("starting");

        public void Finished(ExitCode outcome) => log.Add($"finished {outcome}");
    }

    private sealed class LoggingApp(List<string> log, Func<ExitCode> run) : IApplication
    {
        public ExitCode Run()
        {
            log.Add("run");
            return run();
        }
    }

    [Fact]
    public void Execute_AnnouncesRunsThenConcludesInOrder()
    {
        var log = new List<string>();

        ObservedRun.Of(new LoggingApp(log, () => ExitCode.Of(3)), new LoggingObserver(log)).Execute();

        Assert.Equal(["starting", "run", "finished 3"], log);
    }

    [Fact]
    public void Execute_ReturnsTheApplicationsOutcomeUnchanged()
    {
        var outcome = ExitCode.Of(7);

        Assert.Same(outcome, ObservedRun.Of(new LoggingApp([], () => outcome), new LoggingObserver([])).Execute());
    }

    [Fact]
    public void Execute_WhenTheApplicationThrows_DoesNotReportAnOutcome()
    {
        var log = new List<string>();
        var run = ObservedRun.Of(new LoggingApp(log, () => throw new InvalidOperationException("boom")), new LoggingObserver(log));

        Assert.Throws<InvalidOperationException>(run.Execute);
        Assert.Equal(["starting", "run"], log);
    }

    [Fact]
    public void Of_DoesNotStartTheRun()
    {
        var log = new List<string>();

        ObservedRun.Of(new LoggingApp(log, () => ExitCode.Success), new LoggingObserver(log));

        Assert.Empty(log);
    }

    [Fact]
    public void Of_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => ObservedRun.Of(null!, new LoggingObserver([])));
        Assert.Throws<ArgumentNullException>(() => ObservedRun.Of(new LoggingApp([], () => ExitCode.Success), null!));
    }

    [Fact]
    public void Execute_ASecondTime_SaysWhichStagesTheFirstRunWentThrough()
    {
        var run = ObservedRun.Of(new LoggingApp([], () => ExitCode.Success), new LoggingObserver([]));
        run.Execute();

        var failure = Assert.Throws<InvalidOperationException>(run.Execute);

        Assert.EndsWith("Stages so far: Announcing, Performing, Concluding. The application ended with 0 (success).", failure.Message);
    }

    [Fact]
    public void Execute_AfterAStageFailed_SaysHowFarTheRunGot()
    {
        var starting = ObservedRun.Of(new LoggingApp([], () => ExitCode.Success), new ThrowingObserver());
        Assert.Throws<InvalidOperationException>(starting.Execute);
        var performing = ObservedRun.Of(new LoggingApp([], () => throw new InvalidOperationException("x")), new LoggingObserver([]));
        Assert.Throws<InvalidOperationException>(performing.Execute);

        Assert.EndsWith("Stages so far: Announcing. The first failure was a InvalidOperationException.", Assert.Throws<InvalidOperationException>(starting.Execute).Message);
        Assert.EndsWith("Stages so far: Announcing, Performing. The first failure was a InvalidOperationException.", Assert.Throws<InvalidOperationException>(performing.Execute).Message);
    }

    [Fact]
    public void Execute_RemembersTheKindOfTheFirstFailureOnly()
    {
        var first = true;
        var run = ObservedRun.Of(
            new LoggingApp([], () => first ? throw new IOException("a") : throw new TimeoutException("b")),
            new LoggingObserver([]));
        Assert.Throws<IOException>(run.Execute);
        first = false;

        var failure = Assert.Throws<InvalidOperationException>(run.Execute);

        Assert.Contains("The first failure was a IOException.", failure.Message);
        Assert.DoesNotContain("TimeoutException", failure.Message);
    }

    [Fact]
    public void Execute_ASecondTime_IsRefusedAndNeverRepeatsTheRun()
    {
        var log = new List<string>();
        var run = ObservedRun.Of(new LoggingApp(log, () => ExitCode.Success), new LoggingObserver(log));
        run.Execute();

        var failure = Assert.Throws<InvalidOperationException>(run.Execute);

        Assert.Contains("Announcing while Concluding", failure.Message);
        Assert.Equal(3, log.Count);
    }

    [Fact]
    public void Execute_AfterTheApplicationThrew_IsRefusedAtTheStageItReached()
    {
        var run = ObservedRun.Of(new LoggingApp([], () => throw new InvalidOperationException("boom")), new LoggingObserver([]));
        Assert.Throws<InvalidOperationException>(run.Execute);

        var failure = Assert.Throws<InvalidOperationException>(run.Execute);

        Assert.Contains("failed while Performing cannot be carried on", failure.Message);
        Assert.Contains("asked to enter Announcing", failure.Message);
    }

    [Fact]
    public void Execute_AfterTheObserverThrewOnStarting_NamesTheAnnouncingStage()
    {
        var run = ObservedRun.Of(new LoggingApp([], () => ExitCode.Success), new ThrowingObserver());
        Assert.Throws<InvalidOperationException>(run.Execute);

        var failure = Assert.Throws<InvalidOperationException>(run.Execute);

        Assert.Contains("failed while Announcing", failure.Message);
    }

    [Fact]
    public void Execute_RemembersOnlyTheFirstFailure()
    {
        var run = ObservedRun.Of(new LoggingApp([], () => throw new InvalidOperationException("boom")), new LoggingObserver([]));
        Assert.Throws<InvalidOperationException>(run.Execute);
        Assert.Throws<InvalidOperationException>(run.Execute);

        Assert.Contains("failed while Performing", Assert.Throws<InvalidOperationException>(run.Execute).Message);
    }

    [Fact]
    public void Execute_ASecondTimeSaysWhatTheCompletedRunMayDo()
    {
        var run = ObservedRun.Of(new LoggingApp([], () => ExitCode.Success), new LoggingObserver([]));
        run.Execute();

        Assert.Contains("which may do nothing more, the run is complete", Assert.Throws<InvalidOperationException>(run.Execute).Message);
    }

    private sealed class ThrowingObserver : IApplicationObserver
    {
        public void Starting() => throw new InvalidOperationException("no");

        public void Finished(ExitCode outcome)
        {
        }
    }
}
