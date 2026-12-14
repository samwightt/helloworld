using Halcyon.Domain;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Assembly;

namespace Halcyon.Tests.Output.Writers.Assembly;

public class GreetingWriterStackTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class ReenteringWriter : IGreetingWriter
    {
        public IGreetingWriter? Outer { get; set; }

        public void Write(Greeting greeting) => Outer!.Write(greeting);
    }

    [Fact]
    public void Around_DeliversEachGreetingToTheTextWriter()
    {
        var text = new RecordingWriter();

        GreetingWriterStack.Around(text).Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], text.Written);
    }

    [Fact]
    public void Around_ReturnsAnAlreadyStackedWriterUnchanged()
    {
        var stacked = GreetingWriterStack.Around(new RecordingWriter());

        Assert.Same(stacked, GreetingWriterStack.Around(stacked));
    }

    [Fact]
    public void Around_RefusesAGreetingWrittenWhileOneIsBeingDelivered()
    {
        var text = new ReenteringWriter();
        var stack = GreetingWriterStack.Around(text);
        text.Outer = stack;

        Assert.ThrowsAny<InvalidOperationException>(() => stack.Write(Greeting.HelloWorld));
    }

    [Fact]
    public void Around_CanDeliverRepeatedly()
    {
        var text = new RecordingWriter();
        var stack = GreetingWriterStack.Around(text);

        stack.Write(Greeting.HelloWorld);
        stack.Write(Greeting.HelloWorld);

        Assert.Equal(2, text.Written.Count);
    }

    [Fact]
    public void Around_SerialisesConcurrentWriters()
    {
        var text = new RecordingWriter();
        var stack = GreetingWriterStack.Around(text);

        Parallel.For(0, 200, _ => stack.Write(Greeting.HelloWorld));

        Assert.Equal(200, text.Written.Count);
    }

    [Fact]
    public void Around_RejectsANullWriter() =>
        Assert.Throws<ArgumentNullException>(() => GreetingWriterStack.Around(null!));
}
