using Halcyon.Application.Delivery.Pipeline.Factories;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Factories;

public class DeliveryPipelineFactoryStackTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class EmptyFactory : IDeliveryPipelineFactory
    {
        public DeliveryPipeline Create(DeliveryPlan plan) => null!;
    }

    private static DeliveryPlan Plan() => DeliveryPlan.Silently(Greeting.HelloWorld, new Writer());

    [Fact]
    public void Layer_WrapsInTheCheckedFactory() =>
        Assert.IsType<CheckedDeliveryPipelineFactory>(DeliveryPipelineFactoryLayers.Checked.Wrap(StandardDeliveryPipelineFactory.Instance));

    [Fact]
    public void Safe_StillCreatesPipelinesThroughTheInnerFactory() =>
        Assert.NotNull(DeliveryPipelineFactoryStack.Safe(StandardDeliveryPipelineFactory.Instance).Create(Plan()));

    [Fact]
    public void Safe_FailsWhenTheInnerFactoryAssemblesNothing() =>
        Assert.Throws<InvalidOperationException>(() => DeliveryPipelineFactoryStack.Safe(new EmptyFactory()).Create(Plan()));

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => DeliveryPipelineFactoryStack.Safe(null!));

    [Fact]
    public void Plan_ToPipeline_ChecksItsFactoryThroughTheStack() =>
        Assert.Throws<InvalidOperationException>(() => Plan().ToPipeline(new EmptyFactory()));
}
