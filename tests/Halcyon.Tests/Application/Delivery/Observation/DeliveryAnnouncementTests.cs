using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Observation;

public class DeliveryAnnouncementTests
{
    private sealed class Recording : IDeliveryObserver
    {
        public List<DeliveryReceipt> Seen { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Seen.Add(receipt);
    }

    [Fact]
    public void MadeTo_TellsTheObserverAndReturnsTheReceipt()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var observer = new Recording();

        var returned = DeliveryAnnouncement.Of(receipt).MadeTo(observer);

        Assert.Same(receipt, returned);
        Assert.Equal([receipt], observer.Seen);
    }

    [Fact]
    public void MadeTo_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() =>
            DeliveryAnnouncement.Of(DeliveryReceipt.For(Greeting.HelloWorld)).MadeTo(null!));

    [Fact]
    public void Of_RejectsANullReceipt() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryAnnouncement.Of(null!));

    [Fact]
    public void ObserversAnnounce_GoesThroughTheAnnouncement()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);
        var observer = new Recording();

        Assert.Same(receipt, ((IDeliveryObserver)observer).Announce(receipt));
        Assert.Equal([receipt], observer.Seen);
    }

    [Fact]
    public void NullArguments_SayWhatWasMissing()
    {
        var receipt = Assert.Throws<ArgumentNullException>(() => DeliveryAnnouncement.Of(null!));
        var observer = Assert.Throws<ArgumentNullException>(() =>
            DeliveryAnnouncement.Of(DeliveryReceipt.For(Greeting.HelloWorld)).MadeTo(null!));

        Assert.Equal("receipt", receipt.ParamName);
        Assert.Contains("needs the receipt it announces", receipt.Message);
        Assert.Equal("observer", observer.ParamName);
        Assert.Contains("cannot be announced to a missing observer", observer.Message);
    }
}
