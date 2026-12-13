using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Deliverers.Decorators;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Decorators;

public class NonReentrantGreetingDelivererTests
{
    private sealed class FuncDeliverer(Func<Greeting, DeliveryReceipt> work) : IGreetingDeliverer
    {
        public DeliveryReceipt Deliver(Greeting greeting) => work(greeting);
    }

    [Fact]
    public void Deliver_WhenTheInnerDelivererCallsBack_ReportsTheLoop()
    {
        NonReentrantGreetingDeliverer? deliverer = null;
        deliverer = NonReentrantGreetingDeliverer.Over(new FuncDeliverer(g => deliverer!.Deliver(g)));

        var ex = Assert.Throws<InvalidOperationException>(() => deliverer.Deliver(Greeting.HelloWorld));

        Assert.Contains("already delivering", ex.Message);
    }

    [Fact]
    public void Deliver_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var deliverer = NonReentrantGreetingDeliverer.Over(new FuncDeliverer(_ =>
            fail ? throw new IOException("boom") : throw new NotSupportedException("second")));

        Assert.Throws<IOException>(() => deliverer.Deliver(Greeting.HelloWorld));
        fail = false;

        Assert.Throws<NotSupportedException>(() => deliverer.Deliver(Greeting.HelloWorld));
    }

    [Fact]
    public void Over_RejectsNullDeliverer() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingDeliverer.Over(null!));
}
