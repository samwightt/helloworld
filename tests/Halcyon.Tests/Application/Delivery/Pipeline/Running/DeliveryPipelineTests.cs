using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Running;

public class DeliveryPipelineTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("no greeting");
    }

    private static readonly IGreetingSource Source = FixedGreetingSource.Of(Greeting.HelloWorld);

    [Fact]
    public void Run_DeliversTheSourcesGreetingAndReturnsItsReceipt()
    {
        var writer = new RecordingWriter();

        var receipt = DeliveryPipeline.Of(Source, new GreetingDeliverer(writer)).Run();

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
    }

    [Fact]
    public void Run_WritesNothingWhenTheSourceFails()
    {
        var writer = new RecordingWriter();
        var pipeline = DeliveryPipeline.Of(new ThrowingSource(), new GreetingDeliverer(writer));

        Assert.Throws<InvalidOperationException>(pipeline.Run);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void Run_PullsAFreshGreetingEachTime()
    {
        var writer = new RecordingWriter();
        var pipeline = DeliveryPipeline.Of(Source, new GreetingDeliverer(writer));

        pipeline.Run();
        pipeline.Run();

        Assert.Equal(2, writer.Written.Count);
    }

    [Fact]
    public void Of_RejectsNullStages()
    {
        Assert.Throws<ArgumentNullException>(() => DeliveryPipeline.Of(null!, new GreetingDeliverer(new RecordingWriter())));
        Assert.Throws<ArgumentNullException>(() => DeliveryPipeline.Of(Source, null!));
    }

    [Fact]
    public void PlanToPipeline_RunsTheCheckedSourceThroughTheObservedDeliverer()
    {
        var writer = new RecordingWriter();

        var receipt = DeliveryPlan.Of(Source, writer).ToPipeline().Run();

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
    }

    [Fact]
    public void Of_NamesWhatThePipelineNeeds()
    {
        var source = Assert.Throws<ArgumentNullException>(() => DeliveryPipeline.Of(null!, new GreetingDeliverer(new RecordingWriter())));
        var deliverer = Assert.Throws<ArgumentNullException>(() => DeliveryPipeline.Of(Source, null!));

        Assert.Contains("needs a source to draw greetings from", source.Message);
        Assert.Contains("needs a deliverer to hand greetings to", deliverer.Message);
        Assert.Contains("A delivery pipeline over ", deliverer.Message);
    }
}
