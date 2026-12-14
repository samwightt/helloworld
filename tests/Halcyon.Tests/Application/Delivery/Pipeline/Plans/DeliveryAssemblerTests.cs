using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline.Factories;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Plans;

public class DeliveryAssemblerTests
{
    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Written { get; } = [];

        public void Write(Greeting greeting) => Written.Add(greeting);
    }

    private sealed class RecordingObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    private sealed class EmptySource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    private static readonly IGreetingSource Source = FixedGreetingSource.Of(Greeting.HelloWorld);

    [Fact]
    public void PipelineFor_RunsTheWholePlan()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var receipt = StandardDeliveryPipelineFactory.Instance.Create(new DeliveryPlan(Source, writer, observer)).Run();

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void PipelineFor_WritesNothingWhenTheSourceSuppliesNothing()
    {
        var writer = new RecordingWriter();

        var pipeline = StandardDeliveryPipelineFactory.Instance.Create(DeliveryPlan.Of(new EmptySource(), writer));

        Assert.Throws<InvalidOperationException>(pipeline.Run);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void SourceFor_SuppliesThePlansGreetingAndFailsClearlyOnNothing()
    {
        Assert.Equal(Greeting.HelloWorld, DeliveryAssembler.SourceFor(DeliveryPlan.Of(Source, new RecordingWriter())).Next());

        var failure = Assert.Throws<InvalidOperationException>(() =>
            DeliveryAssembler.SourceFor(DeliveryPlan.Of(new EmptySource(), new RecordingWriter())).Next());
        Assert.Equal("The greeting source EmptySource returned no greeting. It returned nothing itself.", failure.Message);
    }

    [Fact]
    public void DelivererFor_WritesToThePlansWriterThenTellsItsObserver()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var receipt = DeliveryAssembler.DelivererFor(new DeliveryPlan(Source, writer, observer)).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void Assembly_RejectsANullPlan()
    {
        Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.SourceFor(null!));
        Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.DelivererFor(null!));
        Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.PipelineFor(null!, StandardGreetingDelivererFactory.Instance));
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
    public void DelivererFor_WithAFactory_HandsItThePlansWriterAndObserver()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();
        var plan = DeliveryPlan.Of(Source, writer).Observing(observer);
        var factory = new CapturingFactory();

        DeliveryAssembler.DelivererFor(plan, factory);

        Assert.Same(writer, factory.Writer);
        Assert.Same(observer, factory.Observer);
    }

    [Fact]
    public void DelivererFor_WithAFactory_ReturnsWhatTheFactoryCreates()
    {
        var writer = new RecordingWriter();
        var plan = DeliveryPlan.Silently(Source, writer);

        DeliveryAssembler.DelivererFor(plan, new CapturingFactory()).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
    }

    [Fact]
    public void DelivererFor_WithAFactory_RejectsNullArguments()
    {
        var plan = DeliveryPlan.Silently(Source, new RecordingWriter());

        Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.DelivererFor(null!, new CapturingFactory()));
        Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.DelivererFor(plan, null!));
    }

    [Fact]
    public void NullArguments_SayWhichAssemblyStepLackedThem()
    {
        var source = Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.SourceFor(null!));
        var deliverer = Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.DelivererFor(null!, StandardGreetingDelivererFactory.Instance));
        var factory = Assert.Throws<ArgumentNullException>(() =>
            DeliveryAssembler.DelivererFor(new DeliveryPlan(Greeting.HelloWorld, DeliveryTarget.Of(new RecordingWriter(), new RecordingObserver())), null!));

        Assert.Contains("assemble a greeting source from", source.Message);
        Assert.Contains("assemble a deliverer from", deliverer.Message);
        Assert.Equal("deliverers", factory.ParamName);
        Assert.Contains("to assemble the plan's deliverer with", factory.Message);
    }
}
