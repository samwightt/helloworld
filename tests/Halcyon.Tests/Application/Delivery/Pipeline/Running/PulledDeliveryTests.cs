using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Running;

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

    [Fact]
    public void Draw_ReturnsTheSourcesGreeting() =>
        Assert.Equal(Greeting.HelloWorld, PulledDelivery.From(FixedGreetingSource.Of(Greeting.HelloWorld)).Draw().Greeting);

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
    public void Draw_SaysWhichDrawCameBackEmpty()
    {
        var pulled = PulledDelivery.From(new NullSource());

        var first = Assert.Throws<InvalidOperationException>(() => pulled.Draw());
        var second = Assert.Throws<InvalidOperationException>(() => pulled.Draw());

        Assert.DoesNotContain("(request", first.Message);
        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
