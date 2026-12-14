using Halcyon.Application.Delivery.Deliverers.Decorators;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Decorators;

public class GreetingDelivererDecoratorTests
{
    private sealed class RecordingDeliverer : IGreetingDeliverer
    {
        public List<Greeting> Delivered { get; } = [];

        public DeliveryReceipt Deliver(Greeting greeting)
        {
            Delivered.Add(greeting);
            return DeliveryReceipt.For(greeting);
        }
    }

    private sealed class ReviewingDecorator(IGreetingDeliverer inner, List<string> journal) : GreetingDelivererDecorator(inner)
    {
        protected override DeliveryReceipt Review(Greeting greeting, DeliveryReceipt? receipt)
        {
            journal.Add("reviewed");
            return receipt!;
        }
    }

    [Fact]
    public void Deliver_DeliversThroughTheWrappedDelivererThenReviews()
    {
        var inner = new RecordingDeliverer();
        var journal = new List<string>();

        var receipt = new ReviewingDecorator(inner, journal).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], inner.Delivered);
        Assert.Equal(["reviewed"], journal);
        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
    }

    [Fact]
    public void Deliver_RejectsANullGreetingBeforeDelivering()
    {
        var inner = new RecordingDeliverer();
        var journal = new List<string>();

        Assert.Throws<ArgumentNullException>(() => new ReviewingDecorator(inner, journal).Deliver(null!));
        Assert.Empty(inner.Delivered);
        Assert.Empty(journal);
    }

    [Fact]
    public void Constructor_RejectsANullInnerDeliverer() =>
        Assert.Throws<ArgumentNullException>(() => new ReviewingDecorator(null!, []));

    [Fact]
    public void Deliver_DoesNotReviewWhenTheWrappedDelivererFails()
    {
        var journal = new List<string>();
        var failing = new FailingDeliverer();

        Assert.Throws<IOException>(() => new ReviewingDecorator(failing, journal).Deliver(Greeting.HelloWorld));
        Assert.Empty(journal);
    }

    private sealed class FailingDeliverer : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => throw new IOException("down");
    }

    private sealed class NoReceiptDeliverer : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => null!;
    }

    [Fact]
    public void ObservedDeliverer_DoesNotAnnounceAMissingReceipt()
    {
        var announced = new List<DeliveryReceipt>();
        var observed = ObservedGreetingDeliverer.Over(new NoReceiptDeliverer(), new CollectingObserver(announced));

        Assert.Throws<ArgumentNullException>(() => observed.Deliver(Greeting.HelloWorld));
        Assert.Empty(announced);
    }

    private sealed class CollectingObserver(List<DeliveryReceipt> announced) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => announced.Add(receipt);
    }

    [Fact]
    public void NullGreetingAndNullReceipt_AreNamed()
    {
        var greeting = Assert.Throws<ArgumentNullException>(() => new ReviewingDecorator(new RecordingDeliverer(), []).Deliver(null!));
        var receipt = Assert.Throws<ArgumentNullException>(() =>
            ObservedGreetingDeliverer.Over(new NoReceiptDeliverer(), new CollectingObserver([])).Deliver(Greeting.HelloWorld));

        Assert.Contains("ReviewingDecorator was asked to deliver a missing greeting.", greeting.Message);
        Assert.Contains("NoReceiptDeliverer issued no receipt for \"Hello World\", so there is nothing to announce.", receipt.Message);
    }
}
