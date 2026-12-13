using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Deliverers.Stacking;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Factories;

public class StandardGreetingDelivererFactoryTests
{
    private sealed class Writer(List<Greeting> log) : IGreetingWriter
    {
        public void Write(Greeting greeting) => log.Add(greeting);
    }

    private sealed class Observer(List<DeliveryReceipt> log) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => log.Add(receipt);
    }

    [Fact]
    public void Create_DeliversThroughTheWriterAndAnnouncesToTheObserver()
    {
        var written = new List<Greeting>();
        var announced = new List<DeliveryReceipt>();

        var receipt = StandardGreetingDelivererFactory.Instance
            .Create(new Writer(written), new Observer(announced))
            .Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], written);
        Assert.Equal([receipt], announced);
    }

    [Fact]
    public void Create_BuildsTheSameStackAsTheDelivererStack()
    {
        var factory = StandardGreetingDelivererFactory.Instance.Create(new Writer([]), new Observer([]));
        var stack = DelivererStack.For(new Writer([]), new Observer([]));

        Assert.Equal(stack.GetType(), factory.GetType());
    }

    [Fact]
    public void Create_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => StandardGreetingDelivererFactory.Instance.Create(null!, new Observer([])));
        Assert.Throws<ArgumentNullException>(() => StandardGreetingDelivererFactory.Instance.Create(new Writer([]), null!));
    }

    [Fact]
    public void Instance_IsASharedDelivererFactory()
    {
        IGreetingDelivererFactory factory = StandardGreetingDelivererFactory.Instance;

        Assert.Same(factory, StandardGreetingDelivererFactory.Instance);
    }

    [Fact]
    public void TheAssemblerMakesItsDelivererThroughTheFactory()
    {
        var written = new List<Greeting>();
        var plan = DeliveryPlan.Silently(Greeting.HelloWorld, new Writer(written));

        DeliveryAssembler.DelivererFor(plan).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], written);
    }
}
