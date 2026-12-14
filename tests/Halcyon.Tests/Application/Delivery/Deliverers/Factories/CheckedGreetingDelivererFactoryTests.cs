using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Factories;

public class CheckedGreetingDelivererFactoryTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class Observer : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt)
        {
        }
    }

    private sealed class Factory(IGreetingDeliverer? deliverer) : IGreetingDelivererFactory
    {
        public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer) => deliverer!;
    }

    private sealed class Deliverer : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => DeliveryReceipt.For(greeting);
    }

    [Fact]
    public void Create_ReturnsTheDelivererTheFactoryCreates()
    {
        var deliverer = new Deliverer();

        Assert.Same(deliverer, CheckedGreetingDelivererFactory.Over(new Factory(deliverer)).Create(new Writer(), new Observer()));
    }

    [Fact]
    public void Create_FailsWhenTheFactoryCreatesNoDeliverer()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() =>
            CheckedGreetingDelivererFactory.Over(new Factory(null)).Create(new Writer(), new Observer()));

        Assert.Equal("The deliverer factory Factory created no deliverer. It created nothing itself.", thrown.Message);
    }

    [Fact]
    public void Create_RejectsNullArgumentsBeforeAskingTheFactory()
    {
        var checkedFactory = CheckedGreetingDelivererFactory.Over(new Factory(new Deliverer()));

        Assert.Throws<ArgumentNullException>(() => checkedFactory.Create(null!, new Observer()));
        Assert.Throws<ArgumentNullException>(() => checkedFactory.Create(new Writer(), null!));
    }

    [Fact]
    public void Over_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingDelivererFactory.Over(null!));

    [Fact]
    public void TheAssemblerRefusesAFactoryThatCreatesNoDeliverer()
    {
        var plan = DeliveryPlan.Silently(Greeting.HelloWorld, new Writer());

        Assert.Throws<InvalidOperationException>(() => DeliveryAssembler.DelivererFor(plan, new Factory(null)));
    }

    [Fact]
    public void Create_SaysWhichRequestCreatedNothing()
    {
        var factory = CheckedGreetingDelivererFactory.Over(new Factory(null));

        Assert.Throws<InvalidOperationException>(() => factory.Create(new Writer(), new Observer()));
        var second = Assert.Throws<InvalidOperationException>(() => factory.Create(new Writer(), new Observer()));

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }

    [Fact]
    public void Create_SaysWhichPartWasMissing()
    {
        var factory = CheckedGreetingDelivererFactory.Over(new Factory(new Deliverer()));

        var writer = Assert.Throws<ArgumentNullException>(() => factory.Create(null!, new Observer()));
        var observer = Assert.Throws<ArgumentNullException>(() => factory.Create(new Writer(), null!));

        Assert.Contains("CheckedGreetingDelivererFactory cannot create a deliverer without a writer to deliver with", writer.Message);
        Assert.Contains("cannot create a deliverer without an observer to tell", observer.Message);
    }
}
