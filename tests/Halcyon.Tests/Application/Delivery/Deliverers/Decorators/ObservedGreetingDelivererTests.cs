using Halcyon.Application.Delivery.Deliverers.Decorators;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Decorators;

public class ObservedGreetingDelivererTests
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

    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    private sealed class OneGreetingSource : IGreetingSource
    {
        public Greeting Next() => Greeting.HelloWorld;
    }

    private static ObservedGreetingDeliverer Observed(IGreetingWriter writer, IDeliveryObserver observer) =>
        ObservedGreetingDeliverer.Over(new GreetingDeliverer(writer), observer);

    [Fact]
    public void Deliver_WritesAndTellsTheObserverAboutTheReceiptItReturns()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var receipt = Observed(writer, observer).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void Deliver_DoesNotTellTheObserverWhenTheDeliveryFails()
    {
        var observer = new RecordingObserver();

        Assert.Throws<InvalidOperationException>(() => Observed(new FailingWriter(), observer).Deliver(Greeting.HelloWorld));
        Assert.Empty(observer.Receipts);
    }

    [Fact]
    public void Deliver_RejectsNullWithoutTellingTheObserver()
    {
        var observer = new RecordingObserver();

        Assert.Throws<ArgumentNullException>(() => Observed(new RecordingWriter(), observer).Deliver(null!));
        Assert.Empty(observer.Receipts);
    }

    [Fact]
    public void DeliverNext_PullsFromTheSourceAndTellsTheObserver()
    {
        var observer = new RecordingObserver();
        IGreetingDeliverer deliverer = Observed(new RecordingWriter(), observer);

        deliverer.DeliverNext(new OneGreetingSource());

        Assert.Single(observer.Receipts);
    }

    [Fact]
    public void Over_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => ObservedGreetingDeliverer.Over(null!, new RecordingObserver()));
        Assert.Throws<ArgumentNullException>(() => ObservedGreetingDeliverer.Over(new GreetingDeliverer(new RecordingWriter()), null!));
    }
}
