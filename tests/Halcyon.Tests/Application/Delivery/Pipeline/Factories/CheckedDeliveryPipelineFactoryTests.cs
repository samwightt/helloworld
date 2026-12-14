using Halcyon.Application.Delivery.Pipeline.Factories;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Factories;

public class CheckedDeliveryPipelineFactoryTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class Factory(DeliveryPipeline? pipeline) : IDeliveryPipelineFactory
    {
        public int Calls { get; private set; }

        public DeliveryPipeline Create(DeliveryPlan plan)
        {
            Calls++;
            return pipeline!;
        }
    }

    private static DeliveryPlan Plan() => DeliveryPlan.Silently(Greeting.HelloWorld, new Writer());

    [Fact]
    public void Create_ReturnsThePipelineTheFactoryAssembles()
    {
        var pipeline = StandardDeliveryPipelineFactory.Instance.Create(Plan());

        Assert.Same(pipeline, CheckedDeliveryPipelineFactory.Over(new Factory(pipeline)).Create(Plan()));
    }

    [Fact]
    public void Create_FailsWhenTheFactoryAssemblesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedDeliveryPipelineFactory.Over(new Factory(null)).Create(Plan()));

        Assert.Contains("assembled no pipeline", failure.Message);
    }

    [Fact]
    public void Create_RejectsAMissingPlanBeforeAskingTheFactory()
    {
        var inner = new Factory(null);

        Assert.Throws<ArgumentNullException>(() => CheckedDeliveryPipelineFactory.Over(inner).Create(null!));
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Over_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => CheckedDeliveryPipelineFactory.Over(null!));

    [Fact]
    public void ToPipeline_ChecksTheFactoryItIsGiven() =>
        Assert.Throws<InvalidOperationException>(() => Plan().ToPipeline(new Factory(null)));

    [Fact]
    public void ToPipeline_RejectsANullFactory() =>
        Assert.Throws<ArgumentNullException>(() => Plan().ToPipeline(null!));

    [Fact]
    public void Create_SaysWhichRequestAssembledNothing()
    {
        var factory = CheckedDeliveryPipelineFactory.Over(new Factory(null));

        Assert.Throws<InvalidOperationException>(() => factory.Create(Plan()));
        var second = Assert.Throws<InvalidOperationException>(() => factory.Create(Plan()));

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }

    [Fact]
    public void Create_NamesTheFactoryWhenThePlanIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CheckedDeliveryPipelineFactory.Over(new Factory(null)).Create(null!));

        Assert.Contains("CheckedDeliveryPipelineFactory was asked for a pipeline without a delivery plan.", failure.Message);
    }
}
