using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Stacking;

namespace Halcyon.Tests.Application.Stacking;

public class SynchronizedApplicationTests
{
    private sealed class OverlapDetectingApplication : IApplication
    {
        private int _inside;

        public int MostAtOnce { get; private set; }

        public ExitCode Run()
        {
            var now = Interlocked.Increment(ref _inside);
            MostAtOnce = Math.Max(MostAtOnce, now);
            Thread.Sleep(5);
            Interlocked.Decrement(ref _inside);
            return new ExitCode(3);
        }
    }

    [Fact]
    public void Run_ReturnsTheInnerApplicationsCode() =>
        Assert.Equal(new ExitCode(3), SynchronizedApplication.Over(new OverlapDetectingApplication()).Run());

    [Fact]
    public void Run_FromSeveralThreads_NeverOverlaps()
    {
        var inner = new OverlapDetectingApplication();
        var synchronized = SynchronizedApplication.Over(inner);

        Parallel.For(0, 16, _ => synchronized.Run());

        Assert.Equal(1, inner.MostAtOnce);
    }

    [Fact]
    public void Over_RejectsNull() => Assert.Throws<ArgumentNullException>(() => SynchronizedApplication.Over(null!));

    [Fact]
    public void Layer_WrapsInTheSynchronizedApplication() =>
        Assert.IsType<SynchronizedApplication>(ApplicationLayers.Synchronized.Wrap(new OverlapDetectingApplication()));

    [Fact]
    public void Stack_StillRefusesARunStartedFromInsideTheRun()
    {
        var looping = new Looping();
        var safe = ApplicationStack.Safe(looping);
        looping.Outer = safe;

        Assert.Throws<InvalidOperationException>(safe.Run);
    }

    private sealed class Looping : IApplication
    {
        public IApplication? Outer { get; set; }

        public ExitCode Run() => Outer!.Run();
    }
}
