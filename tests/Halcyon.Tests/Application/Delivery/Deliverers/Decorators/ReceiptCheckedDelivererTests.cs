using Halcyon.Application.Delivery.Deliverers.Decorators;
using Halcyon.Application.Delivery.Deliverers.Stacking;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Decorators;

public class ReceiptCheckedDelivererTests
{
    private sealed class FixedReceiptDeliverer(DeliveryReceipt? receipt) : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => receipt!;
    }

    private sealed class ThrowingDeliverer : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => throw new IOException("closed");
    }

    private static readonly Greeting Other = Greeting.Of(new Salutation("Howdy"), new Recipient("Sam"));

    [Fact]
    public void Deliver_ReturnsTheReceiptForTheDeliveredGreeting()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        var checkedDeliverer = ReceiptCheckedDeliverer.Over(new FixedReceiptDeliverer(receipt));

        Assert.Same(receipt, checkedDeliverer.Deliver(Greeting.HelloWorld));
    }

    [Fact]
    public void Deliver_FailsWhenNoReceiptIsIssued()
    {
        var checkedDeliverer = ReceiptCheckedDeliverer.Over(new FixedReceiptDeliverer(null));

        var failure = Assert.Throws<InvalidOperationException>(() => checkedDeliverer.Deliver(Greeting.HelloWorld));
        Assert.StartsWith("The deliverer issued no receipt.", failure.Message);
    }

    [Fact]
    public void Deliver_FailsWhenTheReceiptIsForAnotherGreeting()
    {
        var checkedDeliverer = ReceiptCheckedDeliverer.Over(new FixedReceiptDeliverer(DeliveryReceipt.For(Other)));

        var failure = Assert.Throws<InvalidOperationException>(() => checkedDeliverer.Deliver(Greeting.HelloWorld));
        Assert.StartsWith("The deliverer issued a receipt for a different greeting than it delivered.", failure.Message);
    }

    [Fact]
    public void Deliver_LetsTheInnerDeliverersFailurePropagate() =>
        Assert.Throws<IOException>(() => ReceiptCheckedDeliverer.Over(new ThrowingDeliverer()).Deliver(Greeting.HelloWorld));

    [Fact]
    public void Deliver_RejectsANullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptCheckedDeliverer.Over(new ThrowingDeliverer()).Deliver(null!));

    [Fact]
    public void Over_RejectsANullDeliverer() =>
        Assert.Throws<ArgumentNullException>(() => ReceiptCheckedDeliverer.Over(null!));

    [Fact]
    public void TheProductionStack_StillDeliversAndAnnounces()
    {
        var writer = new RecordingWriter();

        var receipt = DelivererStack.For(writer, CompositeDeliveryObserver.Silent()).Deliver(Greeting.HelloWorld);

        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
        Assert.Equal([Greeting.HelloWorld], writer.Written);
    }

    private sealed class RecordingWriter : Halcyon.Output.Writers.IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }
}
