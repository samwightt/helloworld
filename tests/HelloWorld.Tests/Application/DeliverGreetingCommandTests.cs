using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Application;

public class DeliverGreetingCommandTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("no greeting");
    }

    [Fact]
    public void Execute_WritesTheSourcesGreetingOnceAndReturnsIt()
    {
        var greeting = Salutation.Hello.Greet(new Recipient("Sam"));
        var writer = new RecordingWriter();

        var delivered = new DeliverGreetingCommand(FixedGreetingSource.Of(greeting), writer).Execute();

        Assert.Same(greeting, delivered.Greeting);
        Assert.Equal([greeting], writer.Written);
    }

    [Fact]
    public void Execute_LetsSourceFailuresPropagateWithoutWriting()
    {
        var writer = new RecordingWriter();
        var command = new DeliverGreetingCommand(new ThrowingSource(), writer);

        Assert.Throws<InvalidOperationException>(command.Execute);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void Constructor_RejectsNullCollaborators()
    {
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(null!, new RecordingWriter()));
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(Greeting.HelloWorld, null!));
    }

    private sealed class EmptySource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    [Fact]
    public void Execute_FailsClearlyWithoutWritingWhenTheSourceReturnsNoGreeting()
    {
        var writer = new RecordingWriter();

        Assert.Throws<InvalidOperationException>(new DeliverGreetingCommand(new EmptySource(), writer).Execute);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void Deliver_WritesTheGivenGreetingWithoutConsultingTheSource()
    {
        var writer = new RecordingWriter();
        var command = new DeliverGreetingCommand(new ThrowingSource(), writer);

        var receipt = command.Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(new DeliveryReceipt(Greeting.HelloWorld), receipt);
    }

    [Fact]
    public void Deliver_RejectsNullWithoutWriting()
    {
        var writer = new RecordingWriter();

        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(FixedGreetingSource.Of(Greeting.HelloWorld), writer).Deliver(null!));
        Assert.Empty(writer.Written);
    }

    private sealed class ReceiptSpy : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    [Fact]
    public void Execute_TellsTheGivenObserverAboutTheDelivery()
    {
        var spy = new ReceiptSpy();

        var receipt = new DeliverGreetingCommand(Greeting.HelloWorld.ToSource(), new RecordingWriter(), spy).Execute();

        Assert.Equal([receipt], spy.Receipts);
    }

    [Fact]
    public void Constructor_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(Greeting.HelloWorld.ToSource(), new RecordingWriter(), null!));
}
