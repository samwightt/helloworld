using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Factories;

public class GreetingDelivererFactoryStackTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class EmptyFactory : IGreetingDelivererFactory
    {
        public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer) => null!;
    }

    [Fact]
    public void Layer_WrapsInTheCheckedFactory() =>
        Assert.IsType<CheckedGreetingDelivererFactory>(GreetingDelivererFactoryLayers.Checked.Wrap(StandardGreetingDelivererFactory.Instance));

    [Fact]
    public void Safe_StillCreatesDeliverersThroughTheInnerFactory() =>
        Assert.NotNull(GreetingDelivererFactoryStack.Safe(StandardGreetingDelivererFactory.Instance)
            .Create(new Writer(), CompositeDeliveryObserver.Silent()));

    [Fact]
    public void Safe_FailsWhenTheInnerFactoryCreatesNothing() =>
        Assert.Throws<InvalidOperationException>(
            () => GreetingDelivererFactoryStack.Safe(new EmptyFactory()).Create(new Writer(), CompositeDeliveryObserver.Silent()));

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => GreetingDelivererFactoryStack.Safe(null!));

    [Fact]
    public void Assembler_ChecksItsFactoryThroughTheStack() =>
        Assert.Throws<InvalidOperationException>(
            () => DeliveryAssembler.DelivererFor(DeliveryPlan.Silently(Greeting.HelloWorld, new Writer()), new EmptyFactory()));
}
