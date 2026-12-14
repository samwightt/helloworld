using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application;
using Halcyon.Domain;
using Halcyon.Application.Delivery;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Tests.Application;

public class GreetingAppTests
{
    private sealed class FixedSource(Greeting greeting) : IGreetingSource
    {
        public Greeting Next() => greeting;
    }

    private sealed class RecordingWriter : IGreetingWriter
    {
        public List<Greeting> Greetings { get; } = [];

        public void Write(Greeting greeting) => Greetings.Add(greeting);
    }

    private static readonly Greeting HiSam = new(new Salutation("Hi"), new Recipient("Sam"));

    [Fact]
    public void Run_WritesTheGreetingFromTheSource()
    {
        var writer = new RecordingWriter();

        new GreetingApp(new FixedSource(HiSam), writer).Run();

        Assert.Equal([HiSam], writer.Greetings);
    }

    [Fact]
    public void Run_ReturnsSuccess() =>
        Assert.Equal(ExitCode.Success, new GreetingApp(new FixedSource(HiSam), new RecordingWriter()).Run());

    [Fact]
    public void Run_WithRealCollaborators_PrintsHelloWorld()
    {
        var writer = new RecordingWriter();

        new GreetingApp(Salutation.Hello.Greet(Recipient.World), writer).Run();

        Assert.Equal([new Greeting(Salutation.Hello, Recipient.World)], writer.Greetings);
    }

    [Fact]
    public void Run_WithCustomRecipient_PrintsThatGreeting()
    {
        var writer = new RecordingWriter();

        new GreetingApp(Salutation.Hello.Greet(new Recipient("Ada")), writer).Run();

        Assert.Equal([new Greeting(Salutation.Hello, new Recipient("Ada"))], writer.Greetings);
    }

    [Fact]
    public void Run_CanBeInvokedThroughIApplication()
    {
        var writer = new RecordingWriter();
        IApplication app = new GreetingApp(new FixedSource(HiSam), writer);

        app.Run();

        Assert.Equal([HiSam], writer.Greetings);
    }

    [Fact]
    public void Constructor_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApp(null!, new RecordingWriter()));

    [Fact]
    public void Constructor_RejectsNullWriter() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingApp(new FixedSource(HiSam), null!));

    [Fact]
    public void Delivering_BuildsAnAppThatWritesTheSourcesGreetingAndSucceeds()
    {
        var writer = new RecordingWriter();

        var code = GreetingApp.Delivering(new FixedSource(HiSam), writer).Run();

        Assert.Equal([HiSam], writer.Greetings);
        Assert.Equal(ExitCode.Success, code);
    }

    [Fact]
    public void Delivering_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingApp.Delivering(null!, new RecordingWriter()));
        Assert.Throws<ArgumentNullException>(() => GreetingApp.Delivering(new FixedSource(HiSam), null!));
    }

    private sealed class SpyObserver : IDeliveryObserver
    {
        public List<DeliveryReceipt> Receipts { get; } = [];

        public void Delivered(DeliveryReceipt receipt) => Receipts.Add(receipt);
    }

    [Fact]
    public void Delivering_WithAnObserverTellsItAboutTheDelivery()
    {
        var spy = new SpyObserver();

        var code = GreetingApp.Delivering(new FixedSource(HiSam), new RecordingWriter(), spy).Run();

        Assert.Equal([DeliveryReceipt.For(HiSam)], spy.Receipts);
        Assert.Equal(ExitCode.Success, code);
    }

    [Fact]
    public void Delivering_WithAnObserverRejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingApp.Delivering(new FixedSource(HiSam), new RecordingWriter(), null!));
        Assert.Throws<ArgumentNullException>(() => GreetingApp.Delivering(null!, new RecordingWriter(), new SpyObserver()));
    }

    [Fact]
    public void Constructor_SaysAnAppNeedsAPlan()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new GreetingApp((DeliveryPlan)null!));

        Assert.Equal("plan", failure.ParamName);
        Assert.Contains("nothing to deliver without a delivery plan", failure.Message);
    }
}
