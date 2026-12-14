using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Composition.Decoration.Stacking;

namespace Halcyon.Tests.Composition.Decoration;

public class SynchronizedApplicationFactoryTests
{
    private sealed class FixedApplication : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class OverlapDetectingFactory : IApplicationFactory
    {
        private int _inside;

        public int MostAtOnce { get; private set; }

        public IApplication Create()
        {
            var now = Interlocked.Increment(ref _inside);
            MostAtOnce = Math.Max(MostAtOnce, now);
            Thread.Sleep(5);
            Interlocked.Decrement(ref _inside);
            return new FixedApplication();
        }
    }

    [Fact]
    public void Create_ReturnsWhatTheInnerFactoryCreates() =>
        Assert.IsType<FixedApplication>(SynchronizedApplicationFactory.Over(new OverlapDetectingFactory()).Create());

    [Fact]
    public void Create_FromSeveralThreads_NeverOverlaps()
    {
        var inner = new OverlapDetectingFactory();
        var synchronized = SynchronizedApplicationFactory.Over(inner);

        Parallel.For(0, 16, _ => synchronized.Create());

        Assert.Equal(1, inner.MostAtOnce);
    }

    [Fact]
    public void Over_RejectsNull() => Assert.Throws<ArgumentNullException>(() => SynchronizedApplicationFactory.Over(null!));

    [Fact]
    public void Layer_WrapsInTheSynchronizedFactory() =>
        Assert.IsType<SynchronizedApplicationFactory>(ApplicationFactoryLayers.Synchronized.Wrap(new OverlapDetectingFactory()));

    [Fact]
    public void Stack_StillCreatesThroughTheSafeMarker() =>
        Assert.NotNull(ApplicationFactoryStack.Safe(new OverlapDetectingFactory()).Create());
}
