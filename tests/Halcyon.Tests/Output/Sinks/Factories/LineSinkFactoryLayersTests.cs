using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Sinks.Factories;

public class LineSinkFactoryLayersTests
{
    private sealed class NullFactory : ILineSinkFactory
    {
        public ILineSink Create(TextWriter writer) => null!;
    }

    [Fact]
    public void Checked_WrapsInTheCheckedFactory() =>
        Assert.IsType<CheckedLineSinkFactory>(LineSinkFactoryLayers.Checked.Wrap(SynchronizedLineSinkFactory.Instance));

    [Fact]
    public void Safe_CreatesSinksThroughTheInnerFactory()
    {
        var writer = new StringWriter { NewLine = "\n" };

        LineSinkFactoryStack.Safe(SynchronizedLineSinkFactory.Instance).Create(writer).WriteLine("x");

        Assert.Equal("x\n", writer.ToString());
    }

    [Fact]
    public void Safe_FailsWhenTheInnerFactoryCreatesNothing() =>
        Assert.Throws<InvalidOperationException>(() => LineSinkFactoryStack.Safe(new NullFactory()).Create(new StringWriter()));

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => LineSinkFactoryStack.Safe(null!));
}
