using Halcyon.Application.Delivery.Pipeline.Factories;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Factories;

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

    private sealed class MarkingDelivererFactory : Halcyon.Application.Delivery.Deliverers.Factories.IGreetingDelivererFactory
    {
        public int Created { get; private set; }

        public Halcyon.Application.Delivery.Deliverers.IGreetingDeliverer Create(
            Halcyon.Output.Writers.IGreetingWriter writer,
            Halcyon.Application.Delivery.Observation.IDeliveryObserver observer)
        {
            Created++;
            return Halcyon.Application.Delivery.Deliverers.GreetingDeliverer.Writing(writer);
        }
    }

    private sealed class SinkWriter : Halcyon.Output.Writers.IGreetingWriter
    {
        public List<Halcyon.Domain.Greeting> Written { get; } = [];

        public void Write(Halcyon.Domain.Greeting greeting) => Written.Add(greeting);
    }

    [Fact]
    public void Using_AssemblesPipelinesWithTheGivenDelivererFactory()
    {
        var deliverers = new MarkingDelivererFactory();
        var writer = new SinkWriter();
        var plan = DeliveryPlan.Silently(Halcyon.Domain.Greeting.HelloWorld, writer);

        var receipt = StandardDeliveryPipelineFactory.Using(deliverers).Create(plan).Run();

        Assert.Equal(1, deliverers.Created);
        Assert.Equal([Halcyon.Domain.Greeting.HelloWorld], writer.Written);
        Assert.Equal(Halcyon.Domain.Greeting.HelloWorld, receipt.Greeting);
    }

    [Fact]
    public void Using_RejectsANullDelivererFactory() =>
        Assert.Throws<ArgumentNullException>(() => StandardDeliveryPipelineFactory.Using(null!));

    [Fact]
    public void Instance_UsesTheStandardDelivererStack()
    {
        var writer = new SinkWriter();

        var receipt = StandardDeliveryPipelineFactory.Instance.Create(DeliveryPlan.Silently(Halcyon.Domain.Greeting.HelloWorld, writer)).Run();

        Assert.Equal(Halcyon.Domain.Greeting.HelloWorld, receipt.Greeting);
        Assert.Single(writer.Written);
    }
}
