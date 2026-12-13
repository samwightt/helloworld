using Halcyon.Application.Delivery.Observation.Stacking;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Observation;

public class GuardedDeliveryObserverTests
{
    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Told { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Told.Add(receipt);
    }

    [Fact]
    public void Delivered_PassesPresentReceiptsToTheWrappedObserver()
    {
        var inner = new RecordingObserver();
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        GuardedDeliveryObserver.Over(inner).Delivered(receipt);

        Assert.Equal([receipt], inner.Told);
    }

    [Fact]
    public void Delivered_RefusesAMissingReceiptBeforeAnyObserverIsTold()
    {
        var first = new RecordingObserver();
        var second = new RecordingObserver();
        var composite = CompositeDeliveryObserver.Of(first, second);

        var failure = Assert.Throws<ArgumentNullException>(() => GuardedDeliveryObserver.Over(composite).Delivered(null!));

        Assert.Equal("receipt", failure.ParamName);
        Assert.Empty(first.Told);
        Assert.Empty(second.Told);
    }

    [Fact]
    public void Over_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => GuardedDeliveryObserver.Over(null!));

    [Fact]
    public void Layer_WrapsInAGuard() =>
        Assert.IsType<GuardedDeliveryObserver>(DeliveryObserverLayers.Guarded.Wrap(new RecordingObserver()));

    [Fact]
    public void Layer_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryObserverLayers.Guarded.Wrap(null!));

    [Fact]
    public void Stack_EndsInTheGuardAndStillTellsObservers()
    {
        var inner = new RecordingObserver();
        var safe = DeliveryObserverStack.Safe(inner);
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        safe.Delivered(receipt);

        Assert.IsType<GuardedDeliveryObserver>(safe);
        Assert.Equal([receipt], inner.Told);
        Assert.Throws<ArgumentNullException>(() => DeliveryObserverStack.Safe(null!));
    }
}
