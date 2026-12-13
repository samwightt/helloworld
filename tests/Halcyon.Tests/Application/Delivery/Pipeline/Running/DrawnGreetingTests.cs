using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Running;

public class DrawnGreetingTests
{
    private sealed class Deliverer(Func<Greeting, DeliveryReceipt?> issue, List<Greeting> log) : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting)
        {
            log.Add(greeting);
            return issue(greeting)!;
        }
    }

    [Fact]
    public void Of_KeepsTheGreeting() =>
        Assert.Equal(Greeting.HelloWorld, DrawnGreeting.Of(Greeting.HelloWorld).Greeting);

    [Fact]
    public void Of_RejectsANullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => DrawnGreeting.Of(null!));

    [Fact]
    public void HandTo_DeliversTheGreetingAndReturnsItsReceipt()
    {
        var log = new List<Greeting>();

        var receipt = DrawnGreeting.Of(Greeting.HelloWorld).HandTo(new Deliverer(DeliveryReceipt.For, log));

        Assert.Equal([Greeting.HelloWorld], log);
        Assert.True(receipt.IsFor(Greeting.HelloWorld));
    }

    [Fact]
    public void HandTo_RefusesAReceiptForAnotherGreeting()
    {
        var other = Greeting.Of(Salutation.Hello, new Recipient("Moon"));
        var drawn = DrawnGreeting.Of(Greeting.HelloWorld);

        Assert.Throws<InvalidOperationException>(() =>
            drawn.HandTo(new Deliverer(_ => DeliveryReceipt.For(other), [])));
    }

    [Fact]
    public void HandTo_RefusesAMissingReceipt() =>
        Assert.Throws<InvalidOperationException>(() =>
            DrawnGreeting.Of(Greeting.HelloWorld).HandTo(new Deliverer(_ => null, [])));

    [Fact]
    public void HandTo_RejectsANullDeliverer() =>
        Assert.Throws<ArgumentNullException>(() => DrawnGreeting.Of(Greeting.HelloWorld).HandTo(null!));

    [Fact]
    public void Issue_ReturnsWhatTheDelivererReturnsWithoutVetting()
    {
        var other = Greeting.Of(Salutation.Hello, new Recipient("Moon"));
        var log = new List<Greeting>();

        var receipt = DrawnGreeting.Of(Greeting.HelloWorld).Issue(new Deliverer(_ => DeliveryReceipt.For(other), log));

        Assert.True(receipt!.IsFor(other));
        Assert.Equal([Greeting.HelloWorld], log);
    }

    [Fact]
    public void Issue_RejectsANullDeliverer() =>
        Assert.Throws<ArgumentNullException>(() => DrawnGreeting.Of(Greeting.HelloWorld).Issue(null!));

    [Fact]
    public void Accept_ReturnsAReceiptForTheGreeting()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Same(receipt, DrawnGreeting.Of(Greeting.HelloWorld).Accept(receipt));
    }

    [Fact]
    public void Accept_RefusesAReceiptForAnotherGreeting() =>
        Assert.Throws<InvalidOperationException>(() => DrawnGreeting.Of(Greeting.HelloWorld)
            .Accept(DeliveryReceipt.For(Greeting.Of(Salutation.Hello, new Recipient("Moon")))));

    [Fact]
    public void Accept_RefusesAMissingReceipt() =>
        Assert.Throws<InvalidOperationException>(() => DrawnGreeting.Of(Greeting.HelloWorld).Accept(null));
}
