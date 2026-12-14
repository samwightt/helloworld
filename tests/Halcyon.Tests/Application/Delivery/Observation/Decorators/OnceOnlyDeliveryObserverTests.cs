using Halcyon.Application.Delivery.Observation.Decorators;
using Halcyon.Application.Delivery.Observation.Stacking;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Observation.Decorators;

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

        Assert.Contains("may be announced to an observer once", ex.Message);
        Assert.Contains("the receipt for \"Hello World\" has already been announced to RecordingObserver", ex.Message);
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

        Assert.ThrowsAny<InvalidOperationException>(() => safe.Delivered(receipt));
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

    [Fact]
    public void Delivered_RefusalListsTheLatestReceiptsAnnounced()
    {
        var observer = OnceOnlyDeliveryObserver.Over(new RecordingObserver());
        var receipts = Enumerable.Range(1, 5).Select(i => DeliveryReceipt.For(new Greeting(new Salutation("Hi"), new Recipient($"R{i}")))).ToList();
        receipts.ForEach(observer.Delivered);

        var ex = Assert.Throws<InvalidOperationException>(() => observer.Delivered(receipts[0]));

        Assert.Contains("Latest announced: receipt for \"Hi R3\", receipt for \"Hi R4\", receipt for \"Hi R5\".", ex.Message);
    }

    [Fact]
    public void Delivered_ForgetsTheOldestReceiptOnceTooManyAreRemembered()
    {
        var inner = new RecordingObserver();
        var observer = OnceOnlyDeliveryObserver.Over(inner);
        var receipts = Enumerable.Range(0, OnceOnlyDeliveryObserver.MostRemembered + 1)
            .Select(i => DeliveryReceipt.For(new Greeting(new Salutation("Hi"), new Recipient($"R{i}")))).ToList();
        receipts.ForEach(observer.Delivered);

        observer.Delivered(receipts[0]);
        Assert.Throws<InvalidOperationException>(() => observer.Delivered(receipts[^1]));

        Assert.Equal(receipts.Count + 1, inner.Told.Count);
    }

    [Fact]
    public void Delivered_SaysHowManyReceiptsWereAnnouncedSoFar()
    {
        var observer = OnceOnlyDeliveryObserver.Over(new RecordingObserver());
        var first = DeliveryReceipt.For(Greeting.HelloWorld);
        observer.Delivered(first);
        var one = Assert.Throws<InvalidOperationException>(() => observer.Delivered(first));
        var second = DeliveryReceipt.For(Greeting.HelloWorld);
        observer.Delivered(second);
        var two = Assert.Throws<InvalidOperationException>(() => observer.Delivered(second));

        Assert.EndsWith("1 receipt announced so far.", one.Message);
        Assert.EndsWith("2 receipts announced so far.", two.Message);
    }

    [Fact]
    public void Delivered_NamesTheObserverWhenTheReceiptIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => OnceOnlyDeliveryObserver.Over(new RecordingObserver()).Delivered(null!));

        Assert.Contains("RecordingObserver cannot be told about a missing receipt, so it cannot be recorded as announced.", failure.Message);
    }
}
