using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Plans;

public class DeliveryTargetTests
{
    private sealed class Writer(List<Greeting> log) : IGreetingWriter
    {
        public void Write(Greeting greeting) => log.Add(greeting);
    }

    private sealed class Observer(List<DeliveryReceipt> log) : IDeliveryObserver
    {
        public void Delivered(DeliveryReceipt receipt) => log.Add(receipt);
    }

    private sealed class CapturingFactory : IGreetingDelivererFactory
    {
        public IGreetingWriter? Writer { get; private set; }

        public IDeliveryObserver? Observer { get; private set; }

        public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer)
        {
            Writer = writer;
            Observer = observer;
            return StandardGreetingDelivererFactory.Instance.Create(writer, observer);
        }
    }

    [Fact]
    public void Of_KeepsTheWriterAndObserverInTheirRoles()
    {
        var writer = new Writer([]);
        var observer = new Observer([]);

        var target = DeliveryTarget.Of(writer, observer);

        Assert.Same(writer, target.Writer);
        Assert.Same(observer, target.Observer);
    }

    [Fact]
    public void Of_RejectsNullParts()
    {
        Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(null!, new Observer([])));
        Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(new Writer([]), null!));
    }

    [Fact]
    public void DelivererFrom_HandsTheFactoryBothParts()
    {
        var writer = new Writer([]);
        var observer = new Observer([]);
        var factory = new CapturingFactory();

        DeliveryTarget.Of(writer, observer).DelivererFrom(factory);

        Assert.Same(writer, factory.Writer);
        Assert.Same(observer, factory.Observer);
    }

    [Fact]
    public void DelivererFrom_ReturnsADelivererThatWritesAndAnnounces()
    {
        var written = new List<Greeting>();
        var announced = new List<DeliveryReceipt>();

        var receipt = DeliveryTarget.Of(new Writer(written), new Observer(announced))
            .DelivererFrom(StandardGreetingDelivererFactory.Instance)
            .Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], written);
        Assert.Equal([receipt], announced);
    }

    [Fact]
    public void DelivererFrom_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(new Writer([]), new Observer([])).DelivererFrom(null!));

    [Fact]
    public void ThePlansTarget_IsItsWriterAndObserver()
    {
        var writer = new Writer([]);
        var observer = new Observer([]);
        var plan = DeliveryPlan.Of(Greeting.HelloWorld, writer).Observing(observer);

        Assert.Equal(DeliveryTarget.Of(writer, observer), plan.Target);
    }

    [Fact]
    public void Observing_KeepsTheWriterAndReplacesTheObserver()
    {
        var writer = new Writer([]);
        var first = new Observer([]);
        var second = new Observer([]);

        var changed = DeliveryTarget.Of(writer, first).Observing(second);

        Assert.Same(writer, changed.Writer);
        Assert.Same(second, changed.Observer);
    }

    [Fact]
    public void Observing_LeavesTheOriginalUnchanged()
    {
        var first = new Observer([]);
        var target = DeliveryTarget.Of(new Writer([]), first);

        target.Observing(new Observer([]));

        Assert.Same(first, target.Observer);
    }

    [Fact]
    public void Observing_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(new Writer([]), new Observer([])).Observing(null!));

    [Fact]
    public void APlanBuiltFromATarget_HoldsItsWriterAndObserver()
    {
        var writer = new Writer([]);
        var observer = new Observer([]);

        var plan = new DeliveryPlan(Greeting.HelloWorld, DeliveryTarget.Of(writer, observer));

        Assert.Same(writer, plan.Writer);
        Assert.Same(observer, plan.Observer);
        Assert.Same(Greeting.HelloWorld, plan.Source);
    }

    [Fact]
    public void APlanBuiltFromATarget_RejectsANullTarget() =>
        Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(Greeting.HelloWorld, null!));

    [Fact]
    public void PlanObserving_ChangesOnlyTheObserver()
    {
        var writer = new Writer([]);
        var observer = new Observer([]);
        var plan = DeliveryPlan.Of(Greeting.HelloWorld, writer).Observing(observer);

        Assert.Same(writer, plan.Writer);
        Assert.Same(observer, plan.Observer);
        Assert.Same(Greeting.HelloWorld, plan.Source);
    }

    [Fact]
    public void NullParts_SayWhatTheTargetNeeds()
    {
        var writer = Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(null!, new Observer([])));
        var observer = Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(new Writer([]), null!));
        var factory = Assert.Throws<ArgumentNullException>(() => DeliveryTarget.Of(new Writer([]), new Observer([])).DelivererFrom(null!));

        Assert.Contains("needs a writer to write the greeting with", writer.Message);
        Assert.Contains("needs an observer to tell about the delivery", observer.Message);
        Assert.Equal("deliverers", factory.ParamName);
        Assert.Contains("no deliverer factory to build a deliverer for the Writer target", factory.Message);
    }
}
