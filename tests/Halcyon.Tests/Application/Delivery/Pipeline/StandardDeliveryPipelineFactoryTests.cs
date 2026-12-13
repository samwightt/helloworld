using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Tests.Application.Delivery.Pipeline;

public class StandardDeliveryPipelineFactoryTests
{
    private sealed class Writer(List<Greeting> log) : IGreetingWriter
    {
        public void Write(Greeting greeting) => log.Add(greeting);
    }

    private sealed class RecordingFactory : IDeliveryPipelineFactory
    {
        public DeliveryPlan? Seen { get; private set; }

        public DeliveryPipeline Create(DeliveryPlan plan)
        {
            Seen = plan;
            return StandardDeliveryPipelineFactory.Instance.Create(plan);
        }
    }

    [Fact]
    public void Create_MakesAPipelineThatRunsThePlan()
    {
        var written = new List<Greeting>();
        var plan = DeliveryPlan.Silently(FixedGreetingSource.Of(Greeting.HelloWorld), new Writer(written));

        var receipt = StandardDeliveryPipelineFactory.Instance.Create(plan).Run();

        Assert.Equal([Greeting.HelloWorld], written);
        Assert.True(receipt.IsFor(Greeting.HelloWorld));
    }

    [Fact]
    public void Create_RejectsANullPlan() =>
        Assert.Throws<ArgumentNullException>(() => StandardDeliveryPipelineFactory.Instance.Create(null!));

    [Fact]
    public void Instance_IsShared() =>
        Assert.Same(StandardDeliveryPipelineFactory.Instance, StandardDeliveryPipelineFactory.Instance);

    [Fact]
    public void ToPipeline_AsksTheGivenFactory()
    {
        var written = new List<Greeting>();
        var plan = DeliveryPlan.Silently(FixedGreetingSource.Of(Greeting.HelloWorld), new Writer(written));
        var factory = new RecordingFactory();

        plan.ToPipeline(factory).Run();

        Assert.Same(plan, factory.Seen);
        Assert.Equal([Greeting.HelloWorld], written);
    }

    [Fact]
    public void ToPipeline_RejectsANullFactory()
    {
        var plan = DeliveryPlan.Silently(FixedGreetingSource.Of(Greeting.HelloWorld), new Writer([]));

        Assert.Throws<ArgumentNullException>(() => plan.ToPipeline(null!));
    }
}
