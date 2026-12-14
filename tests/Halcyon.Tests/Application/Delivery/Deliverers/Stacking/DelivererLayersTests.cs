using Halcyon.Application.Delivery.Deliverers.Stacking;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Stacking;

public class DelivererLayersTests
{
    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Told { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Told.Add(receipt);
    }

    private sealed class FixedDeliverer(DeliveryReceipt? receipt) : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => receipt!;
    }

    private static readonly Greeting Other = Greeting.Of(new Salutation("Goodbye"), Recipient.World);

    [Fact]
    public void VerifiedReceipts_PassesAReceiptForTheDeliveredGreeting()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var layered = DelivererLayers.VerifiedReceipts.Wrap(new FixedDeliverer(receipt), new RecordingObserver());

        Assert.Same(receipt, layered.Deliver(Greeting.HelloWorld));
    }

    [Fact]
    public void VerifiedReceipts_RefusesAReceiptForAnotherGreeting()
    {
        var layered = DelivererLayers.VerifiedReceipts.Wrap(new FixedDeliverer(DeliveryReceipt.For(Other)), new RecordingObserver());

        Assert.Throws<InvalidOperationException>(() => layered.Deliver(Greeting.HelloWorld));
    }

    [Fact]
    public void VerifiedReceipts_RefusesAMissingReceipt()
    {
        var layered = DelivererLayers.VerifiedReceipts.Wrap(new FixedDeliverer(null), new RecordingObserver());

        Assert.Throws<InvalidOperationException>(() => layered.Deliver(Greeting.HelloWorld));
    }

    [Fact]
    public void Announced_TellsTheObserverOfTheReceipt()
    {
        var observer = new RecordingObserver();
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        var returned = DelivererLayers.Announced.Wrap(new FixedDeliverer(receipt), observer).Deliver(Greeting.HelloWorld);

        Assert.Same(receipt, returned);
        Assert.Same(receipt, Assert.Single(observer.Told));
    }

    [Fact]
    public void Layers_RejectNullArguments()
    {
        var deliverer = new FixedDeliverer(DeliveryReceipt.For(Greeting.HelloWorld));
        var observer = new RecordingObserver();

        Assert.Throws<ArgumentNullException>(() => DelivererLayers.VerifiedReceipts.Wrap(null!, observer));
        Assert.Throws<ArgumentNullException>(() => DelivererLayers.VerifiedReceipts.Wrap(deliverer, null!));
        Assert.Throws<ArgumentNullException>(() => DelivererLayers.Announced.Wrap(null!, observer));
        Assert.Throws<ArgumentNullException>(() => DelivererLayers.Announced.Wrap(deliverer, null!));
    }

    [Fact]
    public void Layers_InStackOrder_VerifyBeforeAnnouncing()
    {
        var observer = new RecordingObserver();
        var inner = new FixedDeliverer(DeliveryReceipt.For(Other));

        var layered = DelivererLayers.Announced.Wrap(DelivererLayers.VerifiedReceipts.Wrap(inner, observer), observer);

        Assert.Throws<InvalidOperationException>(() => layered.Deliver(Greeting.HelloWorld));
        Assert.Empty(observer.Told);
    }

    [Fact]
    public void Layers_NameThemselvesWhenTheObserverIsMissing()
    {
        var deliverer = new FixedDeliverer(DeliveryReceipt.For(Greeting.HelloWorld));

        var verified = Assert.Throws<ArgumentNullException>(() => DelivererLayers.Guarded.Wrap(deliverer, null!));
        var announced = Assert.Throws<ArgumentNullException>(() => DelivererLayers.NonReentrant.Wrap(deliverer, null!));

        Assert.Equal("observer", verified.ParamName);
        Assert.Contains("GuardedLayer cannot wrap a deliverer without an observer to tell.", verified.Message);
        Assert.Contains("NonReentrantLayer cannot wrap a deliverer without an observer to tell.", announced.Message);
    }
}
