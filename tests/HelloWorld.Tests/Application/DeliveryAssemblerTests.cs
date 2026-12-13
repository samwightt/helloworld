using HelloWorld.Application;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Application;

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

        var receipt = DeliveryAssembler.PipelineFor(new DeliveryPlan(Source, writer, observer)).Run();

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void PipelineFor_WritesNothingWhenTheSourceSuppliesNothing()
    {
        var writer = new RecordingWriter();

        var pipeline = DeliveryAssembler.PipelineFor(DeliveryPlan.Of(new EmptySource(), writer));

        Assert.Throws<InvalidOperationException>(pipeline.Run);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void SourceFor_SuppliesThePlansGreetingAndFailsClearlyOnNothing()
    {
        Assert.Equal(Greeting.HelloWorld, DeliveryAssembler.SourceFor(DeliveryPlan.Of(Source, new RecordingWriter())).Next());

        var failure = Assert.Throws<InvalidOperationException>(() =>
            DeliveryAssembler.SourceFor(DeliveryPlan.Of(new EmptySource(), new RecordingWriter())).Next());
        Assert.Equal("The greeting source returned no greeting.", failure.Message);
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
        Assert.Throws<ArgumentNullException>(() => DeliveryAssembler.PipelineFor(null!));
    }
}
