using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Observation;

public class CompositeDeliveryObserverTests
{
    private sealed class Recording(string name, List<string> log) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => log.Add($"{name}:{receipt.Greeting.Recipient}");
    }

    private sealed class Failing : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => throw new InvalidOperationException("boom");
    }

    private static DeliveryReceipt Receipt() => DeliveryReceipt.For(Greeting.HelloWorld);

    [Fact]
    public void Delivered_TellsEveryObserverInOrder()
    {
        var log = new List<string>();

        CompositeDeliveryObserver.Of(new Recording("a", log), new Recording("b", log)).Delivered(Receipt());

        Assert.Equal(["a:World", "b:World"], log);
    }

    [Fact]
    public void Delivered_WithNoObserversDoesNothing() =>
        CompositeDeliveryObserver.Of().Delivered(Receipt());

    [Fact]
    public void Delivered_StillReachesLaterObserversAfterAFailure()
    {
        var log = new List<string>();
        var composite = CompositeDeliveryObserver.Of(new Recording("a", log), new Failing(), new Recording("c", log));

        Assert.Throws<InvalidOperationException>(() => composite.Delivered(Receipt()));
        Assert.Equal(["a:World", "c:World"], log);
    }

    [Fact]
    public void Of_RejectsNullArrayAndNullElements()
    {
        Assert.Throws<ArgumentNullException>(() => CompositeDeliveryObserver.Of(null!));
        Assert.Throws<ArgumentNullException>(() => CompositeDeliveryObserver.Of(new IDeliveryObserver[] { null! }));
    }

    [Fact]
    public void Of_CopiesTheArray()
    {
        var log = new List<string>();
        var observers = new IDeliveryObserver[] { new Recording("a", log) };
        var composite = CompositeDeliveryObserver.Of(observers);

        observers[0] = new Recording("z", log);
        composite.Delivered(Receipt());

        Assert.Equal(["a:World"], log);
    }

    [Fact]
    public void Then_AppendsAnObserverAndLeavesTheOriginalUnchanged()
    {
        var log = new List<string>();
        var original = CompositeDeliveryObserver.Of(new Recording("a", log));

        var extended = original.Then(new Recording("b", log));
        extended.Delivered(Receipt());
        original.Delivered(Receipt());

        Assert.Equal(["a:World", "b:World", "a:World"], log);
    }

    [Fact]
    public void Then_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CompositeDeliveryObserver.Of().Then(null!));

    [Fact]
    public void Silent_IgnoresDeliveriesAndCanBeExtended()
    {
        var composite = CompositeDeliveryObserver.Silent();
        var receipts = new List<DeliveryReceipt>();

        composite.Delivered(DeliveryReceipt.For(Halcyon.Domain.Greeting.HelloWorld));
        composite.Then(new Collecting(receipts)).Delivered(DeliveryReceipt.For(Halcyon.Domain.Greeting.HelloWorld));

        Assert.Single(receipts);
    }

    private sealed class Collecting(List<DeliveryReceipt> receipts) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => receipts.Add(receipt);
    }

    [Fact]
    public void Over_TellsTheOneObserver()
    {
        var log = new List<string>();

        CompositeDeliveryObserver.Over(new Recording("a", log)).Delivered(Receipt());

        Assert.Equal(["a:World"], log);
    }

    [Fact]
    public void Over_CanBeExtendedWithMoreObserversInOrder()
    {
        var log = new List<string>();

        CompositeDeliveryObserver.Over(new Recording("a", log)).Then(new Recording("b", log)).Delivered(Receipt());

        Assert.Equal(["a:World", "b:World"], log);
    }

    [Fact]
    public void Over_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => CompositeDeliveryObserver.Over(null!));

    [Fact]
    public void Silent_IsAnOverTheNullObserverThatToleratesDeliveries() =>
        CompositeDeliveryObserver.Silent().Delivered(Receipt());
}
