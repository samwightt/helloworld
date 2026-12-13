using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks.Factories;

public class LineSinkFactoryStackTests
{
    private sealed class Sink : ILineSink
    {
        public void WriteLine(string line)
        {
        }
    }

    private sealed class Factory(ILineSink? sink) : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer) => sink!;
    }

    [Fact]
    public void Safe_ReturnsTheSinkTheFactoryCreates()
    {
        var sink = new Sink();

        Assert.Same(sink, LineSinkFactoryStack.Safe(new Factory(sink)).Create(new StringWriter()));
    }

    [Fact]
    public void Safe_FailsWhenTheFactoryCreatesNoSink() =>
        Assert.Throws<InvalidOperationException>(() => LineSinkFactoryStack.Safe(new Factory(null)).Create(new StringWriter()));

    [Fact]
    public void Safe_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => LineSinkFactoryStack.Safe(null!));

    [Fact]
    public void Safe_PutsTheReentryGuardOutsideTheSinkCheck() =>
        Assert.IsType<NonReentrantLineSinkFactory>(LineSinkFactoryStack.Safe(new Factory(new Sink())));

    [Fact]
    public void Safe_WhenAlreadySafe_DoesNotLayerAgain()
    {
        var once = LineSinkFactoryStack.Safe(new Factory(new Sink()));

        Assert.Same(once, LineSinkFactoryStack.Safe(once));
    }
}
