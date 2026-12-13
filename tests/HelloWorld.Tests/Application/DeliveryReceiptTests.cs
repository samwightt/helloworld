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
}
