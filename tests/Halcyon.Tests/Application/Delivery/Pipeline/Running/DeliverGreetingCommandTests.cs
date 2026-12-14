using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Running;

public class DeliverGreetingCommandTests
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

    [Fact]
    public void Execute_WritesTheSourcesGreetingOnceAndReturnsIt()
    {
        var greeting = Salutation.Hello.Greet(new Recipient("Sam"));
        var writer = new RecordingWriter();

        var delivered = new DeliverGreetingCommand(FixedGreetingSource.Of(greeting), writer).Execute();

        Assert.Same(greeting, delivered.Greeting);
        Assert.Equal([greeting], writer.Written);
    }

    [Fact]
    public void Execute_LetsSourceFailuresPropagateWithoutWriting()
    {
        var writer = new RecordingWriter();
        var command = new DeliverGreetingCommand(new ThrowingSource(), writer);

        Assert.Throws<InvalidOperationException>(command.Execute);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void Constructor_RejectsNullCollaborators()
    {
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(null!, new RecordingWriter()));
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(Greeting.HelloWorld, null!));
    }

    private sealed class EmptySource : IGreetingSource
    {
        public Greeting Next() => null!;
    }

    [Fact]
    public void Execute_FailsClearlyWithoutWritingWhenTheSourceReturnsNoGreeting()
    {
        var writer = new RecordingWriter();

        Assert.Throws<InvalidOperationException>(new DeliverGreetingCommand(new EmptySource(), writer).Execute);
        Assert.Empty(writer.Written);
    }

    private sealed class ReceiptSpy : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    [Fact]
    public void Execute_TellsTheGivenObserverAboutTheDelivery()
    {
        var spy = new ReceiptSpy();

        var receipt = new DeliverGreetingCommand(Greeting.HelloWorld.ToSource(), new RecordingWriter(), spy).Execute();

        Assert.Equal([receipt], spy.Receipts);
    }

    [Fact]
    public void Constructor_RejectsANullObserver() =>
        Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand(Greeting.HelloWorld.ToSource(), new RecordingWriter(), null!));

    private sealed class CountingSource : IGreetingSource
    {
        public int Pulls { get; private set; }

        public Greeting Next()
        {
            Pulls++;
            return Greeting.HelloWorld;
        }
    }

    [Fact]
    public void Execute_RepeatedlyPullsAndWritesEachTime()
    {
        var source = new CountingSource();
        var writer = new RecordingWriter();
        var command = new DeliverGreetingCommand(source, writer);

        command.Execute();
        command.Execute();

        Assert.Equal(2, source.Pulls);
        Assert.Equal(2, writer.Written.Count);
    }

    [Fact]
    public void Constructor_DoesNotTouchTheSourceOrWriterUntilExecuted()
    {
        var source = new CountingSource();
        var writer = new RecordingWriter();

        _ = new DeliverGreetingCommand(source, writer);

        Assert.Equal(0, source.Pulls);
        Assert.Empty(writer.Written);
    }

    [Fact]
    public void Constructor_SaysACommandNeedsAPlan()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new DeliverGreetingCommand((DeliveryPlan)null!));

        Assert.Equal("plan", failure.ParamName);
        Assert.Contains("needs a delivery plan to carry out", failure.Message);
    }
}
