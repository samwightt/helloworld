using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;
using Halcyon.Output.Sinks.Decorators.Gating;

namespace Halcyon.Tests.Output.Sinks.Decorators;

public class LineSinkDecoratorTests
{
    private sealed class RecordingSink : ILineSink
    {
        public List<string> Lines { get; } = [];

        public void WriteLine(string line) => Lines.Add(line);
    }

    private sealed class Shouting(ILineSink inner) : LineSinkDecorator(inner)
    {
        public ILineSink Wrapped => Inner;

        protected override void Write(string line) => Inner.WriteLine(line.ToUpperInvariant());
    }

    [Fact]
    public void WriteLine_LetsTheSubclassAddBehaviourAroundTheInnerSink()
    {
        var inner = new RecordingSink();

        new Shouting(inner).WriteLine("hi");

        Assert.Equal(["HI"], inner.Lines);
    }

    [Fact]
    public void Inner_ExposesTheWrappedSinkToSubclasses()
    {
        var inner = new RecordingSink();

        Assert.Same(inner, new Shouting(inner).Wrapped);
    }

    [Fact]
    public void WriteLine_RejectsNullBeforeTheSubclassSeesIt()
    {
        var inner = new RecordingSink();

        Assert.Throws<ArgumentNullException>(() => new Shouting(inner).WriteLine(null!));
        Assert.Empty(inner.Lines);
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new Shouting(null!));

    [Fact]
    public void SynchronizedLineSink_IsALineSinkDecorator() =>
        Assert.IsAssignableFrom<LineSinkDecorator>(new SynchronizedLineSink(new RecordingSink()));

    [Fact]
    public void WriteLine_NamesTheDecoratorWhenTheLineIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new Shouting(new TextWriterLineSink(new StringWriter())).WriteLine(null!));

        Assert.Contains("Shouting was asked to write a missing line.", failure.Message);
    }
}
