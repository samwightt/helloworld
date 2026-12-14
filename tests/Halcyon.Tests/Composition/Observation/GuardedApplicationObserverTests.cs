using Halcyon.Composition.Observation.Running;
using Halcyon.Composition.Observation.Stacking;
using Halcyon.Composition.Observation.Observers;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Observation;

public class GuardedApplicationObserverTests
{
    private sealed class RecordingObserver : IApplicationObserver
    {
        public List<string> Events { get; } = [];

        public void Starting() => Events.Add("starting");

        public void Finished(ExitCode outcome) => Events.Add($"finished {outcome}");
    }

    private sealed class App(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    [Fact]
    public void Starting_And_Finished_ReachTheWrappedObserver()
    {
        var inner = new RecordingObserver();
        var guarded = GuardedApplicationObserver.Over(inner);

        guarded.Starting();
        guarded.Finished(new ExitCode(3));

        Assert.Equal(["starting", "finished 3"], inner.Events);
    }

    [Fact]
    public void Finished_RefusesAMissingOutcomeBeforeAnyObserverIsTold()
    {
        var first = new RecordingObserver();
        var second = new RecordingObserver();
        var composite = CompositeApplicationObserver.Of(first, second);

        var failure = Assert.Throws<ArgumentNullException>(() => GuardedApplicationObserver.Over(composite).Finished(null!));

        Assert.Equal("outcome", failure.ParamName);
        Assert.Empty(first.Events);
        Assert.Empty(second.Events);
    }

    [Fact]
    public void Over_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => GuardedApplicationObserver.Over(null!));

    [Fact]
    public void Layer_WrapsInAGuardAndRejectsNull()
    {
        Assert.IsType<GuardedApplicationObserver>(ApplicationObserverLayers.Guarded.Wrap(new RecordingObserver()));
        Assert.Throws<ArgumentNullException>(() => ApplicationObserverLayers.Guarded.Wrap(null!));
    }

    [Fact]
    public void Stack_EndsInTheGuardAndRejectsNull()
    {
        Assert.IsType<GuardedApplicationObserver>(ApplicationObserverStack.Safe(new RecordingObserver()));
        Assert.Throws<ArgumentNullException>(() => ApplicationObserverStack.Safe(null!));
    }

    [Fact]
    public void Observe_BracketsARunThroughTheGuard()
    {
        var inner = new RecordingObserver();

        IApplicationObserver guarded = GuardedApplicationObserver.Over(inner);
        var outcome = guarded.Observe(new App(new ExitCode(5)));

        Assert.Equal(new ExitCode(5), outcome);
        Assert.Equal(["starting", "finished 5"], inner.Events);
    }

    [Fact]
    public void ObservedApplication_ObservesThroughTheGuard()
    {
        var inner = new RecordingObserver();

        var outcome = ObservedApplication.Observe(new App(ExitCode.Success), inner).Run();

        Assert.Equal(ExitCode.Success, outcome);
        Assert.Equal(["starting", "finished 0"], inner.Events);
    }

    private sealed class BrokenObserver(Exception failure) : IApplicationObserver
    {
        public void Starting() => throw failure;

        public void Finished(ExitCode outcome) => throw failure;
    }

    [Fact]
    public void Starting_NamesTheObserverWhenItFails()
    {
        var cause = new IOException("disk");

        var failure = Assert.Throws<ObserverNotificationException>(GuardedApplicationObserver.Over(new BrokenObserver(cause)).Starting);

        Assert.Equal("BrokenObserver", failure.ObserverName);
        Assert.Equal("that the run was starting", failure.Notification);
        Assert.Equal("The observer BrokenObserver failed when told that the run was starting (notification 1 to it)", failure.Message);
        Assert.Same(cause, failure.InnerException);
    }

    [Fact]
    public void Tell_CountsEveryNotificationToTheObserverSoAFailureSaysHowFarItGot()
    {
        var guarded = GuardedApplicationObserver.Over(new BrokenObserver(new IOException()));

        Assert.Throws<ObserverNotificationException>(guarded.Starting);
        var failure = Assert.Throws<ObserverNotificationException>(() => guarded.Finished(ExitCode.Success));

        Assert.Equal(2, failure.Sequence);
        Assert.EndsWith("(notification 2 to it, after 1 earlier failure)", failure.Message);
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(1, ", after 1 earlier failure")]
    [InlineData(3, ", after 3 earlier failures")]
    public void ObserverNotificationException_SaysHowManyEarlierNotificationsFailed(int earlier, string expected)
    {
        var failure = new ObserverNotificationException(new object(), "x", 5, earlier, new IOException());

        Assert.EndsWith($"(notification 5 to it{expected})", failure.Message);
    }

    [Fact]
    public void ObserverNotificationException_RejectsANonPositiveSequence() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ObserverNotificationException(new object(), "x", 0, 0, new IOException()));

    [Fact]
    public void Finished_NamesTheOutcomeItWasToldAbout()
    {
        var failure = Assert.Throws<ObserverNotificationException>(() =>
            GuardedApplicationObserver.Over(new BrokenObserver(new IOException())).Finished(ExitCode.Failure));

        Assert.EndsWith("when told that the run finished with 1 (failure) (notification 1 to it)", failure.Message);
    }

    [Fact]
    public void Failures_NameTheObserverAtTheBottomOfTheLayers()
    {
        var safe = ApplicationObserverStack.Safe(new BrokenObserver(new IOException()));

        var failure = Assert.Throws<ObserverNotificationException>(safe.Starting);

        Assert.Equal("BrokenObserver", failure.ObserverName);
    }

    [Fact]
    public void Failures_AreNotDressedTwiceOrWhenFatalOrCancelled()
    {
        var named = new ObserverNotificationException(new object(), "x", 1, 0, new IOException());

        Assert.Same(named, Assert.Throws<ObserverNotificationException>(GuardedApplicationObserver.Over(new BrokenObserver(named)).Starting));
        Assert.Throws<OutOfMemoryException>(GuardedApplicationObserver.Over(new BrokenObserver(new OutOfMemoryException())).Starting);
        Assert.Throws<OperationCanceledException>(GuardedApplicationObserver.Over(new BrokenObserver(new OperationCanceledException())).Starting);
    }

    [Fact]
    public void Constructor_RefusesNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new ObserverNotificationException(null!, "x", 1, 0, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new ObserverNotificationException(new object(), null!, 1, 0, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new ObserverNotificationException(new object(), "x", 1, 0, null!));
        Assert.Throws<ArgumentNullException>(() => ObserverNotificationException.Dresses(null!));
    }

    [Fact]
    public void Finished_NamesTheObserverWhenThereIsNoExitCode()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GuardedApplicationObserver.Over(new RecordingObserver()).Finished(null!));

        Assert.Equal("outcome", failure.ParamName);
        Assert.Contains("RecordingObserver cannot be told a run finished without an exit code", failure.Message);
    }
}
