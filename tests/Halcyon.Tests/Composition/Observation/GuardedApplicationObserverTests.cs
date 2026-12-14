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
}
