using Halcyon.Composition.Observation.Running;
using Halcyon.Application.Stacking;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Observation;

namespace Halcyon.Tests.Composition.Observation;

public class ObservedApplicationTests
{
    private sealed class Observer(List<string> log) : IApplicationObserver
    {
        public void Starting() => log.Add("starting");

        public void Finished(ExitCode outcome) => log.Add($"finished:{outcome.Value}");
    }

    private sealed class App(List<string> log, Func<ExitCode> run) : IApplication
    {
        public ExitCode Run()
        {
            log.Add("run");
            return run();
        }
    }

    [Fact]
    public void Run_NotifiesAroundTheInnerRunAndReturnsItsOutcome()
    {
        var log = new List<string>();

        var code = new ObservedApplication(new App(log, () => new ExitCode(5)), new Observer(log)).Run();

        Assert.Equal(new ExitCode(5), code);
        Assert.Equal(["starting", "run", "finished:5"], log);
    }

    [Fact]
    public void Run_WhenTheInnerThrows_PropagatesAndSkipsFinished()
    {
        var log = new List<string>();
        var app = new ObservedApplication(new App(log, () => throw new InvalidOperationException("x")), new Observer(log));

        Assert.Throws<InvalidOperationException>(() => app.Run());
        Assert.Equal(["starting", "run"], log);
    }

    [Fact]
    public void Run_CanBeRepeated_NotifyingEachTime()
    {
        var log = new List<string>();
        var app = new ObservedApplication(new App(log, () => ExitCode.Success), new Observer(log));

        app.Run();
        app.Run();

        Assert.Equal(["starting", "run", "finished:0", "starting", "run", "finished:0"], log);
    }

    [Fact]
    public void Constructor_RejectsNullArguments()
    {
        var app = new App([], () => ExitCode.Success);
        Assert.Throws<ArgumentNullException>(() => new ObservedApplication(null!, new Observer([])));
        Assert.Throws<ArgumentNullException>(() => new ObservedApplication(app, null!));
    }

    [Fact]
    public void ObservedApplication_IsAnApplicationDecorator() =>
        Assert.IsAssignableFrom<ApplicationDecorator>(new ObservedApplication(new App([], () => ExitCode.Success), new Observer([])));

    [Fact]
    public void Observe_ReturnsAnApplicationThatNotifiesTheObserver()
    {
        var log = new List<string>();

        var code = ObservedApplication.Observe(new App(log, () => new ExitCode(2)), new Observer(log)).Run();

        Assert.Equal(new ExitCode(2), code);
        Assert.Equal(["starting", "run", "finished:2"], log);
    }

    [Fact]
    public void Observe_RejectsNullArguments()
    {
        var app = new App([], () => ExitCode.Success);
        Assert.Throws<ArgumentNullException>(() => ObservedApplication.Observe(null!, new Observer([])));
        Assert.Throws<ArgumentNullException>(() => ObservedApplication.Observe(app, null!));
    }

    [Fact]
    public void Observe_TellsStartingThenRunsThenTellsFinishedWithTheOutcome()
    {
        var log = new List<string>();
        IApplicationObserver observer = new Observer(log);

        var outcome = observer.Observe(new App(log, () => ExitCode.Success));

        Assert.Equal(ExitCode.Success, outcome);
        Assert.Equal(["starting", "run", "finished:0"], log);
    }

    [Fact]
    public void Observe_DoesNotTellFinishedWhenTheApplicationFails()
    {
        var log = new List<string>();
        IApplicationObserver observer = new Observer(log);

        Assert.Throws<InvalidOperationException>(() => observer.Observe(new App(log, () => throw new InvalidOperationException("boom"))));

        Assert.DoesNotContain(log, entry => entry.StartsWith("finished", StringComparison.Ordinal));
    }

    [Fact]
    public void Observe_RejectsANullApplication() =>
        Assert.Throws<ArgumentNullException>(() => ((IApplicationObserver)new Observer([])).Observe(null!));
}
