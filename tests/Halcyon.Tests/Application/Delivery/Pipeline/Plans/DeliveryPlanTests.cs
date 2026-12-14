using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Plans;

public class DeliveryPlanTests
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

    private static readonly IGreetingSource Source = FixedGreetingSource.Of(Greeting.HelloWorld);

    [Fact]
    public void Constructor_KeepsItsThreeParts()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var plan = new DeliveryPlan(Source, writer, observer);

        Assert.Same(Source, plan.Source);
        Assert.Same(writer, plan.Writer);
        Assert.Same(observer, plan.Observer);
    }

    [Fact]
    public void Constructor_RejectsNullParts()
    {
        Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(null!, new RecordingWriter(), new RecordingObserver()));
        Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(Source, null!, new RecordingObserver()));
        Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(Source, new RecordingWriter(), null!));
    }

    [Fact]
    public void Of_PlansADeliveryWithAnEmptyObserver()
    {
        var plan = DeliveryPlan.Of(Source, new RecordingWriter());

        plan.Observer.Delivered(DeliveryReceipt.For(Greeting.HelloWorld));
        Assert.NotNull(plan.Observer);
    }

    [Fact]
    public void Observing_ReplacesOnlyTheObserver()
    {
        var writer = new RecordingWriter();
        var original = DeliveryPlan.Of(Source, writer);
        var observer = new RecordingObserver();

        var observed = original.Observing(observer);

        Assert.Same(observer, observed.Observer);
        Assert.Same(Source, observed.Source);
        Assert.Same(writer, observed.Writer);
        Assert.NotSame(observer, original.Observer);
    }

    [Fact]
    public void Observing_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => DeliveryPlan.Of(Source, new RecordingWriter()).Observing(null!));

    [Fact]
    public void ToCommand_DeliversWritesAndNotifies()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var receipt = DeliveryPlan.Of(Source, writer).Observing(observer).ToCommand().Execute();

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void GreetingApp_RunsAPlanAndReportsSuccess()
    {
        var writer = new RecordingWriter();

        var code = new GreetingApp(DeliveryPlan.Of(Source, writer)).Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Single(writer.Written);
    }

    [Fact]
    public void Plans_RejectANullPlan()
    {
        Assert.Throws<ArgumentNullException>(() => new GreetingApp((DeliveryPlan)null!));
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand((DeliveryPlan)null!));
    }

    private sealed class EmptySource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    [Fact]
    public void CheckedSource_SuppliesThePlansGreeting() =>
        Assert.Equal(Greeting.HelloWorld, DeliveryAssembler.SourceFor(DeliveryPlan.Of(Source, new RecordingWriter())).Next());

    [Fact]
    public void CheckedSource_FailsClearlyWhenTheSourceSuppliesNothing() =>
        Assert.Throws<InvalidOperationException>(() => DeliveryAssembler.SourceFor(DeliveryPlan.Of(new EmptySource(), new RecordingWriter())).Next());

    [Fact]
    public void ToDeliverer_WritesToThePlansWriterAndNotifiesItsObserver()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var receipt = DeliveryAssembler.DelivererFor(DeliveryPlan.Of(Source, writer).Observing(observer)).Deliver(Greeting.HelloWorld);

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void Deliver_PullsWritesAndAnnouncesInOneStep()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        var receipt = DeliveryPlan.Of(Source, writer).Observing(observer).ToPipeline().Run();

        Assert.Equal(DeliveryReceipt.For(Greeting.HelloWorld), receipt);
        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal([receipt], observer.Receipts);
    }

    [Fact]
    public void Deliver_WritesNothingAndAnnouncesNothingWhenTheSourceSuppliesNothing()
    {
        var writer = new RecordingWriter();
        var observer = new RecordingObserver();

        Assert.Throws<InvalidOperationException>(() => DeliveryPlan.Of(new EmptySource(), writer).Observing(observer).ToPipeline().Run());
        Assert.Empty(writer.Written);
        Assert.Empty(observer.Receipts);
    }

    [Fact]
    public void Deliver_CanBeRepeatedAndWritesEachTime()
    {
        var writer = new RecordingWriter();
        var plan = DeliveryPlan.Of(Source, writer);

        plan.ToPipeline().Run();
        plan.ToPipeline().Run();

        Assert.Equal(2, writer.Written.Count);
    }

    [Fact]
    public void Silently_KeepsItsSourceAndWriter()
    {
        var writer = new RecordingWriter();

        var plan = DeliveryPlan.Silently(Source, writer);

        Assert.Same(Source, plan.Source);
        Assert.Same(writer, plan.Writer);
    }

    [Fact]
    public void Silently_ObservesWithTheSilentComposite()
    {
        var plan = DeliveryPlan.Silently(Source, new RecordingWriter());

        Assert.IsType<CompositeDeliveryObserver>(plan.Observer);
        plan.Observer.Delivered(DeliveryReceipt.For(Greeting.HelloWorld));
    }

    [Fact]
    public void Silently_StillDeliversThroughTheWriter()
    {
        var writer = new RecordingWriter();

        var receipt = DeliveryPlan.Silently(Source, writer).ToPipeline().Run();

        Assert.Equal([Greeting.HelloWorld], writer.Written);
        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
    }

    [Fact]
    public void Silently_RejectsNullParts()
    {
        Assert.Throws<ArgumentNullException>(() => DeliveryPlan.Silently(null!, new RecordingWriter()));
        Assert.Throws<ArgumentNullException>(() => DeliveryPlan.Silently(Source, null!));
    }

    [Fact]
    public void NullParts_SayWhatThePlanNeedsThemFor()
    {
        var source = Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(null!, new RecordingWriter(), new RecordingObserver()));
        var writer = Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(Source, null!, new RecordingObserver()));
        var observer = Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(Source, new RecordingWriter(), null!));
        var target = Assert.Throws<ArgumentNullException>(() => new DeliveryPlan(Source, (DeliveryTarget)null!));

        Assert.Contains("needs a source to draw the greeting from", source.Message);
        Assert.Contains("needs a writer to write the greeting with", writer.Message);
        Assert.Contains("needs an observer to tell about the delivery", observer.Message);
        Assert.Equal("target", target.ParamName);
        Assert.Contains("needs a target (a writer and an observer) to deliver to", target.Message);
    }
}
