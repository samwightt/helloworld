using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Domain.Sources;

namespace Halcyon.Tests.Application.Delivery;

public class PulledDeliveryTests
{
    private sealed class Deliverer(List<Greeting> log) : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting)
        {
            log.Add(greeting);
            return DeliveryReceipt.For(greeting);
        }
    }

    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new IOException("empty");
    }

    [Fact]
    public void Through_DeliversTheGreetingTheSourceSupplies()
    {
        var log = new List<Greeting>();

        var receipt = PulledDelivery.From(FixedGreetingSource.Of(Greeting.HelloWorld)).Through(new Deliverer(log));

        Assert.Equal([Greeting.HelloWorld], log);
        Assert.True(receipt.IsFor(Greeting.HelloWorld));
    }

    [Fact]
    public void Through_DeliversNothingWhenTheSourceFails()
    {
        var log = new List<Greeting>();

        Assert.Throws<IOException>(() => PulledDelivery.From(new ThrowingSource()).Through(new Deliverer(log)));

        Assert.Empty(log);
    }

    [Fact]
    public void From_RejectsANullSource() =>
        Assert.Throws<ArgumentNullException>(() => PulledDelivery.From(null!));

    [Fact]
    public void Through_RejectsANullDeliverer() =>
        Assert.Throws<ArgumentNullException>(() =>
            PulledDelivery.From(FixedGreetingSource.Of(Greeting.HelloWorld)).Through(null!));

    [Fact]
    public void DeliverNext_GoesThroughThePulledDelivery()
    {
        var log = new List<Greeting>();
        IGreetingDeliverer deliverer = new Deliverer(log);

        deliverer.DeliverNext(FixedGreetingSource.Of(Greeting.HelloWorld));

        Assert.Equal([Greeting.HelloWorld], log);
    }

    private sealed class NullSource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    private sealed class WrongReceiptDeliverer : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => DeliveryReceipt.For(Greeting.HelloWorld);
    }

    private sealed class NoReceiptDeliverer : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => null!;
    }

    [Fact]
    public void Draw_ReturnsTheSourcesGreeting() =>
        Assert.Equal(Greeting.HelloWorld, PulledDelivery.From(FixedGreetingSource.Of(Greeting.HelloWorld)).Draw());

    [Fact]
    public void Draw_RefusesASourceThatSuppliesNothing() =>
        Assert.Throws<InvalidOperationException>(() => PulledDelivery.From(new NullSource()).Draw());

    [Fact]
    public void Through_DeliversNothingWhenTheSourceSuppliesNothing()
    {
        var log = new List<Greeting>();

        Assert.Throws<InvalidOperationException>(() => PulledDelivery.From(new NullSource()).Through(new Deliverer(log)));

        Assert.Empty(log);
    }

    [Fact]
    public void HandOver_ReturnsTheReceiptForTheGreeting()
    {
        var log = new List<Greeting>();

        var receipt = PulledDelivery.From(new NullSource()).HandOver(Greeting.HelloWorld, new Deliverer(log));

        Assert.True(receipt.IsFor(Greeting.HelloWorld));
        Assert.Equal([Greeting.HelloWorld], log);
    }

    [Fact]
    public void HandOver_RefusesAReceiptForAnotherGreeting()
    {
        var other = Greeting.Of(Salutation.Hello, new Recipient("Moon"));

        Assert.Throws<InvalidOperationException>(() =>
            PulledDelivery.From(new NullSource()).HandOver(other, new WrongReceiptDeliverer()));
    }

    [Fact]
    public void HandOver_RefusesAMissingReceipt() =>
        Assert.Throws<InvalidOperationException>(() =>
            PulledDelivery.From(new NullSource()).HandOver(Greeting.HelloWorld, new NoReceiptDeliverer()));

    [Fact]
    public void HandOver_RejectsNullArguments()
    {
        var pulled = PulledDelivery.From(new NullSource());

        Assert.Throws<ArgumentNullException>(() => pulled.HandOver(null!, new Deliverer([])));
        Assert.Throws<ArgumentNullException>(() => pulled.HandOver(Greeting.HelloWorld, null!));
    }
}
