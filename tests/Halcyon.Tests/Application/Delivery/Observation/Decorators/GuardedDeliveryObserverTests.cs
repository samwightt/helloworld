using Halcyon.Application.Delivery.Observation.Decorators;
using Halcyon.Application.Delivery.Observation.Stacking;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Observation.Decorators;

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

    private sealed class BrokenObserver(Exception failure) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => throw failure;
    }

    [Fact]
    public void Delivered_NamesTheObserverAndTheGreetingWhenItFails()
    {
        var cause = new IOException("disk");

        var failure = Assert.Throws<DeliveryObserverException>(() =>
            GuardedDeliveryObserver.Over(new BrokenObserver(cause)).Delivered(DeliveryReceipt.For(Greeting.HelloWorld)));

        Assert.Equal("BrokenObserver", failure.ObserverName);
        Assert.Equal("The observer BrokenObserver failed when told about the delivery of \"Hello World\" (delivery 1 to it)", failure.Message);
        Assert.Same(cause, failure.InnerException);
    }

    [Fact]
    public void Delivered_CountsDeliveriesToTheObserverSoAFailureSaysHowFarItGot()
    {
        var guarded = GuardedDeliveryObserver.Over(new FailsOnSecond());
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        guarded.Delivered(receipt);
        var failure = Assert.Throws<DeliveryObserverException>(() => guarded.Delivered(receipt));

        Assert.Equal(2, failure.Sequence);
        Assert.EndsWith("(delivery 2 to it)", failure.Message);
    }

    private sealed class FailsOnSecond : IDeliveryObserver
    {
        private int _seen;

        public void Delivered(DeliveryReceipt receipt)
        {
            if (++_seen == 2)
            {
                throw new IOException("second");
            }
        }
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(1, ", after 1 earlier failure")]
    [InlineData(2, ", after 2 earlier failures")]
    public void DeliveryObserverException_SaysHowManyEarlierDeliveriesFailed(int earlier, string expected)
    {
        var failure = new DeliveryObserverException(new object(), DeliveryReceipt.For(Greeting.HelloWorld), 4, earlier, new IOException());

        Assert.EndsWith($"(delivery 4 to it{expected})", failure.Message);
    }

    [Fact]
    public void DeliveryObserverException_RejectsANonPositiveSequence() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeliveryObserverException(new object(), DeliveryReceipt.For(Greeting.HelloWorld), 0, 0, new IOException()));

    [Fact]
    public void Delivered_NamesTheObserverAtTheBottomOfTheLayers()
    {
        var safe = DeliveryObserverStack.Safe(new BrokenObserver(new IOException()));

        var failure = Assert.Throws<DeliveryObserverException>(() => safe.Delivered(DeliveryReceipt.For(Greeting.HelloWorld)));

        Assert.Equal("BrokenObserver", failure.ObserverName);
    }

    [Fact]
    public void Delivered_DoesNotDressAFailureTwiceOrAFatalOrCancelledOne()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var named = new DeliveryObserverException(new object(), receipt, 1, 0, new IOException());

        Assert.Same(named, Assert.Throws<DeliveryObserverException>(() => GuardedDeliveryObserver.Over(new BrokenObserver(named)).Delivered(receipt)));
        Assert.Throws<OutOfMemoryException>(() => GuardedDeliveryObserver.Over(new BrokenObserver(new OutOfMemoryException())).Delivered(receipt));
        Assert.Throws<OperationCanceledException>(() => GuardedDeliveryObserver.Over(new BrokenObserver(new OperationCanceledException())).Delivered(receipt));
    }

    [Fact]
    public void Exception_RefusesNulls()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        Assert.Throws<ArgumentNullException>(() => new DeliveryObserverException(null!, receipt, 1, 0, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new DeliveryObserverException(new object(), null!, 1, 0, new IOException()));
        Assert.Throws<ArgumentNullException>(() => new DeliveryObserverException(new object(), receipt, 1, 0, null!));
        Assert.Throws<ArgumentNullException>(() => DeliveryObserverException.Dresses(null!));
    }

    [Fact]
    public void Delivered_NamesTheGuardedObserverWhenTheReceiptIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GuardedDeliveryObserver.Over(new RecordingObserver()).Delivered(null!));

        Assert.Contains("RecordingObserver cannot be told about a missing receipt.", failure.Message);
    }
}
