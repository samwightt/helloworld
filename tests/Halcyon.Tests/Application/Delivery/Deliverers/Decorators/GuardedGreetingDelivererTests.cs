using Halcyon.Application.Delivery.Deliverers.Decorators;
using Halcyon.Application.Delivery.Deliverers.Stacking;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Decorators;

public class GuardedGreetingDelivererTests
{
    private sealed class CountingDeliverer : IGreetingDeliverer
    {
        public int Calls { get; private set; }

        public DeliveryReceipt Deliver(Greeting greeting)
        {
            Calls++;
            return DeliveryReceipt.For(greeting);
        }
    }

    private sealed class Writer : IGreetingWriter
    {
        public int Written { get; private set; }

        public void Write(Greeting greeting) => Written++;
    }

    private sealed class Observer : IDeliveryObserver
    {
        public int Told { get; private set; }

        public void Delivered(DeliveryReceipt receipt) => Told++;
    }

    [Fact]
    public void Deliver_PassesPresentGreetingsToTheWrappedDeliverer()
    {
        var inner = new CountingDeliverer();

        var receipt = GuardedGreetingDeliverer.Over(inner).Deliver(Greeting.HelloWorld);

        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Deliver_RefusesAMissingGreetingBeforeTheWrappedDelivererSeesIt()
    {
        var inner = new CountingDeliverer();

        var failure = Assert.Throws<ArgumentNullException>(() => GuardedGreetingDeliverer.Over(inner).Deliver(null!));

        Assert.Equal("greeting", failure.ParamName);
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Over_RejectsANullDeliverer() =>
        Assert.Throws<ArgumentNullException>(() => GuardedGreetingDeliverer.Over(null!));

    [Fact]
    public void Layer_WrapsInAGuardAndRejectsNulls()
    {
        Assert.IsType<GuardedGreetingDeliverer>(DelivererLayers.Guarded.Wrap(new CountingDeliverer(), new Observer()));
        Assert.Throws<ArgumentNullException>(() => DelivererLayers.Guarded.Wrap(new CountingDeliverer(), null!));
        Assert.Throws<ArgumentNullException>(() => DelivererLayers.Guarded.Wrap(null!, new Observer()));
    }

    [Fact]
    public void Stack_FailsBeforeWritingOrAnnouncingWhenTheGreetingIsMissing()
    {
        var writer = new Writer();
        var observer = new Observer();
        var stacked = DelivererStack.For(writer, observer);

        Assert.IsType<GuardedGreetingDeliverer>(stacked);
        Assert.Throws<ArgumentNullException>(() => stacked.Deliver(null!));
        Assert.Equal(0, writer.Written);
        Assert.Equal(0, observer.Told);
    }

    [Fact]
    public void Stack_StillWritesAndAnnouncesPresentGreetings()
    {
        var writer = new Writer();
        var observer = new Observer();

        var receipt = DelivererStack.For(writer, observer).DeliverNext(FixedGreetingSource.Of(Greeting.HelloWorld));

        Assert.Equal(Greeting.HelloWorld, receipt.Greeting);
        Assert.Equal(1, writer.Written);
        Assert.Equal(1, observer.Told);
    }

    [Fact]
    public void Deliver_NamesTheGuardWhenTheGreetingIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GuardedGreetingDeliverer.Over(new CountingDeliverer()).Deliver(null!));

        Assert.Contains("GuardedGreetingDeliverer was asked to deliver a missing greeting.", failure.Message);
    }
}
