using HelloWorld.Application;
using HelloWorld.Domain;

namespace HelloWorld.Tests.Application;

public class DeliveryReceiptTests
{
    [Fact]
    public void Receipt_RecordsTheDeliveredGreeting() =>
        Assert.Same(Greeting.HelloWorld, new DeliveryReceipt(Greeting.HelloWorld).Greeting);

    [Fact]
    public void For_IssuesAReceiptEqualToOneBuiltDirectly() =>
        Assert.Equal(new DeliveryReceipt(Greeting.HelloWorld), DeliveryReceipt.For(Greeting.HelloWorld));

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

    private sealed class NullWriter : HelloWorld.Output.IGreetingWriter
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
}
