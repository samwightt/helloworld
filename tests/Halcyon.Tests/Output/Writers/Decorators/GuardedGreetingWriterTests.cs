using Halcyon.Output.Failures;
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

    private sealed class FailsOnSecond : IGreetingWriter
    {
        private int _calls;

        public void Write(Greeting greeting)
        {
            if (++_calls is 2 or 3)
            {
                throw new IOException("gone");
            }
        }
    }

    [Fact]
    public void Write_NumbersEachGreetingAndCountsEarlierFailures()
    {
        var writer = GuardedGreetingWriter.Over(new FailsOnSecond());
        writer.Write(Greeting.HelloWorld);

        var second = Assert.Throws<GreetingWriteException>(() => writer.Write(Greeting.HelloWorld));
        var third = Assert.Throws<GreetingWriteException>(() => writer.Write(Greeting.HelloWorld));

        Assert.Equal((2, 0), (second.Sequence, second.EarlierFailures));
        Assert.Equal((3, 1), (third.Sequence, third.EarlierFailures));
        Assert.EndsWith("(request 3, after 1 earlier failure)", third.Message);
    }

    [Fact]
    public void Write_NamesTheGuardInTheNullMessage()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GuardedGreetingWriter.Over(new RecordingWriter()).Write(null!));

        Assert.Contains("cannot write a missing greeting", failure.Message);
    }
}
