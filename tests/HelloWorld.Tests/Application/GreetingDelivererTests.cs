using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Application;

public class GreetingDelivererTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class FailingWriter : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw new InvalidOperationException("closed");
    }

    [Fact]
    public void Deliver_WritesTheGreetingAndIssuesItsReceipt()
    {
        var writer = new RecordingWriter();

        var receipt = new GreetingDeliverer(writer).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(DeliveryReceipt.For(Greeting.HelloWorld), receipt);
    }

    [Fact]
    public void Deliver_IssuesNoReceiptWhenTheWriterFails() =>
        Assert.Throws<InvalidOperationException>(() => new GreetingDeliverer(new FailingWriter()).Deliver(Greeting.HelloWorld));

    [Fact]
    public void Deliver_RejectsNullWithoutWriting()
    {
        var writer = new RecordingWriter();

        Assert.Throws<ArgumentNullException>(() => new GreetingDeliverer(writer).Deliver(null!));
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void Constructor_RejectsANullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingDeliverer(null!));
}
