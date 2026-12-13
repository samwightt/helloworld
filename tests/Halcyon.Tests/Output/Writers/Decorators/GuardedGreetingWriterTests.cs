using Halcyon.Domain;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Assembly;
using Halcyon.Output.Writers.Decorators;

namespace Halcyon.Tests.Output.Writers.Decorators;

public class GuardedGreetingWriterTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    [Fact]
    public void Write_PassesPresentGreetingsToTheWrappedWriter()
    {
        var inner = new RecordingWriter();

        GuardedGreetingWriter.Over(inner).Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], inner.Written);
    }

    [Fact]
    public void Write_RefusesAMissingGreetingBeforeTheWrappedWriterSeesIt()
    {
        var inner = new RecordingWriter();

        var failure = Assert.Throws<ArgumentNullException>(() => GuardedGreetingWriter.Over(inner).Write(null!));

        Assert.Equal("greeting", failure.ParamName);
        Assert.Empty(inner.Written);
    }

    [Fact]
    public void Over_RejectsANullWriter() =>
        Assert.Throws<ArgumentNullException>(() => GuardedGreetingWriter.Over(null!));

    [Fact]
    public void Layer_WrapsInAGuard() =>
        Assert.IsType<GuardedGreetingWriter>(GreetingWriterLayers.Guarded.Wrap(new RecordingWriter()));

    [Fact]
    public void Layer_RejectsANullWriter() =>
        Assert.Throws<ArgumentNullException>(() => GreetingWriterLayers.Guarded.Wrap(null!));

    [Fact]
    public void Stack_EndsInTheGuard_SoANullFailsBeforeTheLockOrTheReentryFlag()
    {
        var inner = new RecordingWriter();
        var stacked = GreetingWriterStack.Around(inner);

        Assert.IsType<GuardedGreetingWriter>(stacked);
        Assert.Throws<ArgumentNullException>(() => stacked.Write(null!));
        Assert.Empty(inner.Written);
        stacked.Write(Greeting.HelloWorld);
        Assert.Single(inner.Written);
    }
}
