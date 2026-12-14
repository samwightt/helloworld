using Halcyon.Application.Delivery.Deliverers.Stacking;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Stacking;

public class DelivererStackTests
{
    private sealed class Journal
    {
        public List<string> Events { get; } = [];
    }

    private sealed class JournalWriter(Journal journal) : IGreetingWriter
    {
        public void Write(Greeting greeting) => journal.Events.Add("written");
    }

    private sealed class JournalObserver(Journal journal) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => journal.Events.Add("announced");
    }

    private sealed class ThrowingWriter : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw new IOException("closed");
    }

    private sealed class CallbackObserver : IDeliveryObserver
    {
        public Halcyon.Application.Delivery.Deliverers.IGreetingDeliverer? Deliverer { get; set; }

        public void Delivered(DeliveryReceipt receipt) => Deliverer!.Deliver(receipt.Greeting);
    }

    [Fact]
    public void For_WhenAnObserverDeliversAgain_ReportsTheLoopInsteadOfRecursing()
    {
        var observer = new CallbackObserver();
        var deliverer = DelivererStack.For(new JournalWriter(new Journal()), observer);
        observer.Deliverer = deliverer;

        var ex = Assert.ThrowsAny<InvalidOperationException>(() => deliverer.Deliver(Greeting.HelloWorld));

        Assert.Contains("already delivering", ex.InnerException!.Message);
    }

    [Fact]
    public void For_WritesThenAnnounces()
    {
        var journal = new Journal();

        DelivererStack.For(new JournalWriter(journal), new JournalObserver(journal)).Deliver(Greeting.HelloWorld);

        Assert.Equal(["written", "announced"], journal.Events);
    }

    [Fact]
    public void For_IssuesAReceiptForTheGreeting()
    {
        var journal = new Journal();

        var receipt = DelivererStack.For(new JournalWriter(journal), new JournalObserver(journal)).Deliver(Greeting.HelloWorld);

        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
    }

    [Fact]
    public void For_DoesNotAnnounceAFailedWrite()
    {
        var journal = new Journal();
        var deliverer = DelivererStack.For(new ThrowingWriter(), new JournalObserver(journal));

        Assert.Throws<IOException>(() => deliverer.Deliver(Greeting.HelloWorld));
        Assert.Empty(journal.Events);
    }

    [Fact]
    public void For_RejectsNullParts()
    {
        var journal = new Journal();
        Assert.Throws<ArgumentNullException>(() => DelivererStack.For(null!, new JournalObserver(journal)));
        Assert.Throws<ArgumentNullException>(() => DelivererStack.For(new JournalWriter(journal), null!));
    }
}
