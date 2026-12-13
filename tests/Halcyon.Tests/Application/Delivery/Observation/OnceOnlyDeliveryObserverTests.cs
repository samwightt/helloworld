using Halcyon.Application.Delivery.Observation.Stacking;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Observation;

public class OnceOnlyDeliveryObserverTests
{
    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Told { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Told.Add(receipt);
    }

    [Fact]
    public void Delivered_ForwardsADistinctReceipt()
    {
        var inner = new RecordingObserver();
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        OnceOnlyDeliveryObserver.Over(inner).Delivered(receipt);

        Assert.Equal([receipt], inner.Told);
    }

    [Fact]
    public void Delivered_RefusesTheSameReceiptTwice_AndDoesNotForwardIt()
    {
        var inner = new RecordingObserver();
        var observer = OnceOnlyDeliveryObserver.Over(inner);
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        observer.Delivered(receipt);

        var ex = Assert.Throws<InvalidOperationException>(() => observer.Delivered(receipt));

        Assert.Contains("once", ex.Message);
        Assert.Single(inner.Told);
    }

    [Fact]
    public void Delivered_AcceptsEqualButSeparateReceipts()
    {
        var inner = new RecordingObserver();
        var observer = OnceOnlyDeliveryObserver.Over(inner);

        observer.Delivered(DeliveryReceipt.For(Greeting.HelloWorld));
        observer.Delivered(DeliveryReceipt.For(Greeting.HelloWorld));

        Assert.Equal(2, inner.Told.Count);
    }

    [Fact]
    public void Delivered_RejectsAMissingReceipt() =>
        Assert.Throws<ArgumentNullException>(() => OnceOnlyDeliveryObserver.Over(new RecordingObserver()).Delivered(null!));

    [Fact]
    public void Stack_Safe_RefusesARepeatedReceipt()
    {
        var safe = DeliveryObserverStack.Safe(new RecordingObserver());
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        safe.Delivered(receipt);

        Assert.Throws<InvalidOperationException>(() => safe.Delivered(receipt));
    }

    [Fact]
    public void Over_RejectsNullObserver() =>
        Assert.Throws<ArgumentNullException>(() => OnceOnlyDeliveryObserver.Over(null!));

    [Fact]
    public void Stack_Safe_WhenAlreadySafe_DoesNotLayerAgain()
    {
        var once = DeliveryObserverStack.Safe(new RecordingObserver());

        Assert.Same(once, DeliveryObserverStack.Safe(once));
    }
}
