using HelloWorld.Application;
using HelloWorld.Composition;

namespace HelloWorld.Tests.Composition;

public class CompositeApplicationObserverTests
{
    private sealed class Recording(string name, List<string> log) : IApplicationObserver
    {
        public void Starting() => log.Add($"{name}:start");

        public void Finished(ExitCode outcome) => log.Add($"{name}:finish{outcome.Value}");
    }

    [Fact]
    public void Notifications_ReachEveryObserverInOrder()
    {
        var log = new List<string>();
        var composite = CompositeApplicationObserver.Of(new Recording("a", log), new Recording("b", log));

        composite.Starting();
        composite.Finished(new ExitCode(4));

        Assert.Equal(["a:start", "b:start", "a:finish4", "b:finish4"], log);
    }

    [Fact]
    public void Empty_NotifiesNobodyAndDoesNotThrow()
    {
        var composite = CompositeApplicationObserver.Of();

        composite.Starting();
        composite.Finished(ExitCode.Success);
    }

    [Fact]
    public void Of_RejectsNullElementsAndNullArray()
    {
        Assert.Throws<ArgumentNullException>(() => CompositeApplicationObserver.Of(new IApplicationObserver[] { null! }));
        Assert.Throws<ArgumentNullException>(() => CompositeApplicationObserver.Of(null!));
    }

    [Fact]
    public void Of_CopiesTheObserversSoLaterChangesDoNotAffectIt()
    {
        var log = new List<string>();
        var observers = new IApplicationObserver[] { new Recording("a", log) };
        var composite = CompositeApplicationObserver.Of(observers);

        observers[0] = new Recording("z", log);
        composite.Starting();

        Assert.Equal(["a:start"], log);
    }

    [Fact]
    public void ObservedApplication_NotifiesEveryObserverOfTheRun()
    {
        var log = new List<string>();
        var observer = CompositeApplicationObserver.Of(new Recording("a", log), new Recording("b", log));

        ObservedApplication.Observe(new FixedApp(), observer).Run();

        Assert.Equal(["a:start", "b:start", "a:finish0", "b:finish0"], log);
    }

    private sealed class FixedApp : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    [Fact]
    public void Then_AppendsAnObserverAndLeavesTheOriginalUnchanged()
    {
        var log = new List<string>();
        var original = CompositeApplicationObserver.Of(new Recording("a", log));

        var extended = original.Then(new Recording("b", log));
        extended.Starting();
        original.Starting();

        Assert.Equal(["a:start", "b:start", "a:start"], log);
    }

    [Fact]
    public void Then_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CompositeApplicationObserver.Of().Then(null!));

    [Fact]
    public void Silent_IgnoresNotificationsAndCanBeExtended()
    {
        var log = new List<string>();
        var composite = CompositeApplicationObserver.Silent();

        composite.Starting();
        composite.Finished(ExitCode.Success);
        var extended = composite.Then(new Recording("r", log));
        extended.Starting();

        Assert.Equal(["r:start"], log);
    }
}
