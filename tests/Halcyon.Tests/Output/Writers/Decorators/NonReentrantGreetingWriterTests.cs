using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Decorators;
using Halcyon.Output.Writers.Factories;

namespace Halcyon.Tests.Output.Writers.Decorators;

public class NonReentrantGreetingWriterTests
{
    private sealed class Recording : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class Failing : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw new IOException("down");
    }

    private sealed class WritesBackIntoItself : IGreetingWriter
    {
        public IGreetingWriter? Outer { get; set; }

        public void Write(Greeting greeting) => Outer!.Write(greeting);
    }

    [Fact]
    public void Write_DeliversToTheWrappedWriter()
    {
        var inner = new Recording();

        NonReentrantGreetingWriter.Over(inner).Write(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], inner.Written);
    }

    [Fact]
    public void Write_AllowsSuccessiveDeliveries()
    {
        var inner = new Recording();
        var writer = NonReentrantGreetingWriter.Over(inner);

        writer.Write(Greeting.HelloWorld);
        writer.Write(Greeting.HelloWorld);

        Assert.Equal(2, inner.Written.Count);
    }

    [Fact]
    public void Write_RefusesANestedDeliveryInsteadOfRecursing()
    {
        var inner = new WritesBackIntoItself();
        var writer = NonReentrantGreetingWriter.Over(inner);
        inner.Outer = writer;

        var error = Assert.Throws<InvalidOperationException>(() => writer.Write(Greeting.HelloWorld));

        Assert.Contains("re-entered", error.Message);
    }

    [Fact]
    public void Write_CanBeUsedAgainAfterTheWrappedWriterFails()
    {
        var failing = NonReentrantGreetingWriter.Over(new Failing());

        Assert.Throws<IOException>(() => failing.Write(Greeting.HelloWorld));
        Assert.Throws<IOException>(() => failing.Write(Greeting.HelloWorld));
    }

    [Fact]
    public void Write_CanBeUsedAgainAfterARefusedNestedDelivery()
    {
        var inner = new WritesBackIntoItself();
        var writer = NonReentrantGreetingWriter.Over(inner);
        inner.Outer = writer;
        Assert.Throws<InvalidOperationException>(() => writer.Write(Greeting.HelloWorld));

        var recording = new Recording();
        inner.Outer = NonReentrantGreetingWriter.Over(recording);

        writer.Write(Greeting.HelloWorld);

        Assert.Single(recording.Written);
    }

    [Fact]
    public void Write_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingWriter.Over(new Recording()).Write(null!));

    [Fact]
    public void Over_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingWriter.Over(null!));

    [Fact]
    public void GreetingWriters_GuardTheirCompositeAgainstReentry()
    {
        var output = new StringWriter { NewLine = "\n" };
        var writer = StandardGreetingWriterFactory.Instance.Create(TextWriterLineSink.Over(output), GreetingLayout.Classic);

        writer.Write(Greeting.HelloWorld);

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Write_RefusesWithTheExactReentryMessage()
    {
        var inner = new WritesBackIntoItself();
        var writer = NonReentrantGreetingWriter.Over(inner);
        inner.Outer = writer;

        var error = Assert.Throws<InvalidOperationException>(() => writer.Write(Greeting.HelloWorld));

        Assert.Equal("A greeting writer was re-entered while it was already delivering a greeting. [WritesBackIntoItself] It called back into the stack itself. It is being re-entered on the thread that is already running it.", error.Message);
    }
}
