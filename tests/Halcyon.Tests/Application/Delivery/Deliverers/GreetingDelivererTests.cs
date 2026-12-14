using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers;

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

    [Fact]
    public void NullObserver_IgnoresDeliveriesAndIsShared()
    {
        NullDeliveryObserver.Instance.Delivered(DeliveryReceipt.For(Greeting.HelloWorld));

        Assert.Same(NullDeliveryObserver.Instance, NullDeliveryObserver.Instance);
    }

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

        IGreetingDeliverer deliverer = new GreetingDeliverer(writer);

        var receipt = deliverer.DeliverNext(new OneGreetingSource());

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(new DeliveryReceipt(Greeting.HelloWorld), receipt);
    }

    [Fact]
    public void DeliverNext_WritesNothingWhenTheSourceFails()
    {
        var writer = new RecordingWriter();

        IGreetingDeliverer deliverer = new GreetingDeliverer(writer);

        Assert.Throws<InvalidOperationException>(() => deliverer.DeliverNext(new FailingSource()));
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void DeliverNext_RejectsNullSource()
        {
        IGreetingDeliverer deliverer = new GreetingDeliverer(new RecordingWriter());

        Assert.Throws<ArgumentNullException>(() => deliverer.DeliverNext(null!));
    }

    [Fact]
    public void Writing_MakesADelivererThatWritesAndIssuesAReceipt()
    {
        var writer = new RecordingWriter();

        var receipt = GreetingDeliverer.Writing(writer).Deliver(Greeting.HelloWorld);

        Assert.True(receipt.IsFor(Greeting.HelloWorld));
        Assert.Equal([Greeting.HelloWorld], writer.Written);
    }

    [Fact]
    public void Writing_RejectsANullWriter() =>
        Assert.Throws<ArgumentNullException>(() => GreetingDeliverer.Writing(null!));

    [Fact]
    public void Deliver_NamesTheDelivererWhenTheGreetingIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new GreetingDeliverer(new RecordingWriter()).Deliver(null!));

        Assert.Contains("GreetingDeliverer was asked to deliver a missing greeting.", failure.Message);
    }
}
