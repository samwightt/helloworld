using Halcyon.Composition.Observation.Stacking;
using Halcyon.Composition.Observation.Observers;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Observation;

public class OrderedApplicationObserverTests
{
    private sealed class Recorder : IApplicationObserver
    {
        public List<string> Events { get; } = [];

        public bool FailOnStart { get; set; }

        public void Starting()
        {
            if (FailOnStart) throw new IOException("boom");
            Events.Add("starting");
        }

        public void Finished(ExitCode outcome) => Events.Add("finished");
    }

    [Fact]
    public void StartingThenFinished_IsForwardedInOrder_AndMayRepeat()
    {
        var recorder = new Recorder();
        var observer = OrderedApplicationObserver.Over(recorder);

        observer.Starting();
        observer.Finished(ExitCode.Success);
        observer.Starting();
        observer.Finished(ExitCode.Success);

        Assert.Equal(["starting", "finished", "starting", "finished"], recorder.Events);
    }

    [Fact]
    public void Finished_WithoutStarting_IsRefusedAndNotForwarded()
    {
        var recorder = new Recorder();
        var observer = OrderedApplicationObserver.Over(recorder);

        var ex = Assert.Throws<InvalidOperationException>(() => observer.Finished(ExitCode.Success));

        Assert.Contains("had not started", ex.Message);
        Assert.Empty(recorder.Events);
    }

    [Fact]
    public void Starting_WhileARunIsUnfinished_IsRefused()
    {
        var recorder = new Recorder();
        var observer = OrderedApplicationObserver.Over(recorder);
        observer.Starting();

        var ex = Assert.Throws<InvalidOperationException>(() => observer.Starting());

        Assert.Contains("had not finished", ex.Message);
        Assert.Single(recorder.Events);
    }

    [Fact]
    public void Starting_WhenTheInnerObserverFails_LeavesTheObserverIdle()
    {
        var recorder = new Recorder { FailOnStart = true };
        var observer = OrderedApplicationObserver.Over(recorder);

        Assert.Throws<IOException>(() => observer.Starting());
        recorder.FailOnStart = false;
        observer.Starting();

        Assert.Equal(["starting"], recorder.Events);
    }

    [Fact]
    public void Over_RejectsNullObserver() =>
        Assert.Throws<ArgumentNullException>(() => OrderedApplicationObserver.Over(null!));

    [Fact]
    public void Stack_Safe_RefusesAFinishWithoutAStart()
    {
        var safe = ApplicationObserverStack.Safe(new Recorder());

        Assert.ThrowsAny<InvalidOperationException>(() => safe.Finished(ExitCode.Success));
    }

    [Fact]
    public void Stack_Safe_StillRejectsAMissingOutcomeBeforeTheOrderCheck()
    {
        var safe = ApplicationObserverStack.Safe(new Recorder());
        safe.Starting();

        Assert.Throws<ArgumentNullException>(() => safe.Finished(null!));
    }

    [Fact]
    public void Stack_Safe_WhenAlreadySafe_DoesNotLayerAgain()
    {
        var once = ApplicationObserverStack.Safe(new Recorder());

        Assert.Same(once, ApplicationObserverStack.Safe(once));
    }

    [Fact]
    public void Starting_WhileARunIsOpen_SaysHowManyRunsHaveBeenAnnounced()
    {
        var observer = OrderedApplicationObserver.Over(new Recorder());
        observer.Starting();
        observer.Finished(ExitCode.Success);
        observer.Starting();

        var failure = Assert.Throws<InvalidOperationException>(observer.Starting);

        Assert.EndsWith("Runs started: 2, finished: 1. The last one ended with 0 (success).", failure.Message);
    }

    [Fact]
    public void Finished_WithoutStarting_SaysHowManyRunsHaveBeenAnnounced()
    {
        var observer = OrderedApplicationObserver.Over(new Recorder());
        observer.Starting();
        observer.Finished(ExitCode.Success);

        var failure = Assert.Throws<InvalidOperationException>(() => observer.Finished(ExitCode.Success));

        Assert.Contains("had not started", failure.Message);
        Assert.EndsWith("Runs started: 1, finished: 1. The last one ended with 0 (success).", failure.Message);
    }

    [Fact]
    public void Starting_CountsAnAnnouncementTheObserverFailedOn()
    {
        var recorder = new Recorder { FailOnStart = true };
        var observer = OrderedApplicationObserver.Over(recorder);
        Assert.Throws<IOException>(observer.Starting);

        var failure = Assert.Throws<InvalidOperationException>(() => observer.Finished(ExitCode.Success));

        Assert.EndsWith("Runs started: 1, finished: 0. 1 could not be started.", failure.Message);
    }

    [Fact]
    public void Starting_WhileARunIsOpen_NamesTheOutcomeOfTheLatestFinishedRun()
    {
        var observer = OrderedApplicationObserver.Over(new Recorder());
        observer.Starting();
        observer.Finished(ExitCode.Of(7));
        observer.Starting();
        observer.Finished(ExitCode.Failure);
        observer.Starting();

        var failure = Assert.Throws<InvalidOperationException>(observer.Starting);

        Assert.EndsWith("Runs started: 3, finished: 2. The last one ended with 1 (failure).", failure.Message);
    }
}
