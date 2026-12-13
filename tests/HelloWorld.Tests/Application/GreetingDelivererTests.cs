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

    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    [Fact]
    public void Deliver_TellsTheObserverAboutTheReceiptItReturns()
    {
        var observer = new RecordingObserver();

        var receipt = new GreetingDeliverer(new RecordingWriter(), observer).Deliver(Greeting.HelloWorld);

        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void Deliver_DoesNotTellTheObserverWhenTheWriterFails()
    {
        var observer = new RecordingObserver();

        Assert.Throws<InvalidOperationException>(() => new GreetingDeliverer(new FailingWriter(), observer).Deliver(Greeting.HelloWorld));
        Assert.Empty(observer.Receipts);
    }

    [Fact]
    public void Constructor_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingDeliverer(new RecordingWriter(), null!));

    [Fact]
    public void NullObserver_IgnoresDeliveriesAndIsShared()
    {
        NullDeliveryObserver.Instance.Delivered(DeliveryReceipt.For(Greeting.HelloWorld));

        Assert.Same(NullDeliveryObserver.Instance, NullDeliveryObserver.Instance);
    }

    [Fact]
    public void Observing_SwapsTheObserverAndKeepsTheWriter()
    {
        var writer = new RecordingWriter();
        var first = new RecordingObserver();
        var second = new RecordingObserver();
        var original = new GreetingDeliverer(writer, first);

        original.Observing(second).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Empty(first.Receipts);
        Assert.Single(second.Receipts);
    }

    [Fact]
    public void Observing_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingDeliverer(new RecordingWriter()).Observing(null!));

    private sealed class OneGreetingSource : IGreetingSource
    {
        public Greeting Next() => Greeting.HelloWorld;
    }

    private sealed class FailingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("empty");
    }

    [Fact]
    public void DeliverNext_WritesTheSourcesGreetingAndIssuesItsReceipt()
    {
        var writer = new RecordingWriter();

        var receipt = new GreetingDeliverer(writer).DeliverNext(new OneGreetingSource());

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(new DeliveryReceipt(Greeting.HelloWorld), receipt);
    }

    [Fact]
    public void DeliverNext_TellsTheObserverAboutTheDelivery()
    {
        var observer = new RecordingObserver();
        var deliverer = new GreetingDeliverer(new RecordingWriter(), observer);

        deliverer.DeliverNext(new OneGreetingSource());

        Assert.Single(observer.Receipts);
    }

    [Fact]
    public void DeliverNext_WritesNothingWhenTheSourceFails()
    {
        var writer = new RecordingWriter();

        Assert.Throws<InvalidOperationException>(() => new GreetingDeliverer(writer).DeliverNext(new FailingSource()));
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void DeliverNext_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingDeliverer(new RecordingWriter()).DeliverNext(null!));
}
