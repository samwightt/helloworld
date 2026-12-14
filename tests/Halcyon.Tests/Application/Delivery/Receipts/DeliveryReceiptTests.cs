using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Receipts;

public class DeliveryReceiptTests
{
    [Fact]
    public void Receipt_RecordsTheDeliveredGreeting() =>
        Assert.Same(Greeting.HelloWorld, new DeliveryReceipt(Greeting.HelloWorld).Greeting);

    [Fact]
    public void For_IssuesAReceiptEqualToOneBuiltDirectly() =>
        Assert.Equal(new DeliveryReceipt(Greeting.HelloWorld), DeliveryReceipt.For(Greeting.HelloWorld));

    private sealed class StubWriter(List<Greeting> log, Exception? failure = null) : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
            if (failure is not null) throw failure;
            log.Add(greeting);
        }
    }

    [Fact]
    public void AfterWriting_WritesTheGreetingOnceAndIssuesItsReceipt()
    {
        var log = new List<Greeting>();

        var receipt = DeliveryReceipt.AfterWriting(new StubWriter(log), Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], log);
        Assert.True(receipt.IsFor(Greeting.HelloWorld));
    }

    [Fact]
    public void AfterWriting_PropagatesAWriterFailure()
    {
        var failure = new InvalidOperationException("boom");

        var thrown = Assert.Throws<InvalidOperationException>(() =>
            DeliveryReceipt.AfterWriting(new StubWriter([], failure), Greeting.HelloWorld));

        Assert.Same(failure, thrown);
    }

    [Fact]
    public void AfterWriting_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => DeliveryReceipt.AfterWriting(null!, Greeting.HelloWorld));
        Assert.Throws<ArgumentNullException>(() => DeliveryReceipt.AfterWriting(new StubWriter([]), null!));
    }

    [Fact]
    public void For_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryReceipt.For(null!));

    [Fact]
    public void Constructor_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new DeliveryReceipt(null!));

    [Fact]
    public void Receipts_CompareByGreeting() =>
        Assert.Equal(new DeliveryReceipt(Greeting.HelloWorld), new DeliveryReceipt(Greeting.HelloWorld));

    [Fact]
    public void Command_ReturnsAReceiptForTheGreetingItDelivered()
    {
        var greeting = Salutation.Hello.Greet(new Recipient("Sam"));
        var command = new DeliverGreetingCommand(FixedGreetingSource.Of(greeting), new NullWriter());

        Assert.Equal(new DeliveryReceipt(greeting), command.Execute());
    }

    private sealed class NullWriter : Halcyon.Output.Writers.IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    [Fact]
    public void AnnouncedTo_TellsTheObserverAboutItself()
    {
        var observer = new RecordingObserver();
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        receipt.AnnouncedTo(observer);

        Assert.Same(receipt, Assert.Single(observer.Receipts));
    }

    [Fact]
    public void AnnouncedTo_ReturnsTheSameReceipt()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Same(receipt, receipt.AnnouncedTo(new RecordingObserver()));
    }

    [Fact]
    public void AnnouncedTo_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryReceipt.For(Greeting.HelloWorld).AnnouncedTo(null!));

    [Fact]
    public void IsFor_IsTrueForTheDeliveredGreeting() =>
        Assert.True(DeliveryReceipt.For(Greeting.HelloWorld).IsFor(Greeting.Of(new Salutation("Hello"), new Recipient("World"))));

    [Fact]
    public void IsFor_IsFalseForADifferentGreeting() =>
        Assert.False(DeliveryReceipt.For(Greeting.HelloWorld).IsFor(Greeting.Of(new Salutation("Howdy"), new Recipient("Sam"))));

    [Fact]
    public void IsFor_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryReceipt.For(Greeting.HelloWorld).IsFor(null!));

    private sealed class CountingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Seen { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Seen.Add(receipt);
    }

    [Fact]
    public void Announce_TellsTheObserverOnceAndReturnsTheReceipt()
    {
        var observer = new CountingObserver();
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        var returned = ((IDeliveryObserver)observer).Announce(receipt);

        Assert.Same(receipt, returned);
        Assert.Equal([receipt], observer.Seen);
    }

    [Fact]
    public void Announce_RejectsANullReceiptWithoutTellingTheObserver()
    {
        var observer = new CountingObserver();

        Assert.Throws<ArgumentNullException>(() => ((IDeliveryObserver)observer).Announce(null!));

        Assert.Empty(observer.Seen);
    }

    [Fact]
    public void AnnouncedTo_GoesThroughTheObserversAnnounce()
    {
        var observer = new CountingObserver();
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Same(receipt, receipt.AnnouncedTo(observer));
        Assert.Equal([receipt], observer.Seen);
    }

    [Fact]
    public void Describe_NamesTheGreetingTheReceiptIsFor() =>
        Assert.Equal("receipt for \"Hello World\"", DeliveryReceipt.For(Greeting.HelloWorld).Describe());

    [Fact]
    public void NullGreetings_AreNamed()
    {
        var made = Assert.Throws<ArgumentNullException>(() => new DeliveryReceipt(null!));
        var asked = Assert.Throws<ArgumentNullException>(() => DeliveryReceipt.For(Greeting.HelloWorld).IsFor(null!));

        Assert.Contains("A delivery receipt needs the greeting it is for.", made.Message);
        Assert.Contains("The receipt for \"Hello World\" cannot say whether it is for a missing greeting.", asked.Message);
    }
}
