using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Deliverers.Factories;

public class NonReentrantGreetingDelivererFactoryTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class FuncFactory(Func<IGreetingWriter, IDeliveryObserver, IGreetingDeliverer> work) : IGreetingDelivererFactory
    {
        public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer) => work(writer, observer);
    }

    private static IGreetingDeliverer Standard(IGreetingWriter w, IDeliveryObserver o) =>
        StandardGreetingDelivererFactory.Instance.Create(w, o);

    [Fact]
    public void Create_ServesSequentialRequests()
    {
        var factory = NonReentrantGreetingDelivererFactory.Over(new FuncFactory(Standard));

        Assert.NotNull(factory.Create(new Writer(), NullDeliveryObserver.Instance));
        Assert.NotNull(factory.Create(new Writer(), NullDeliveryObserver.Instance));
    }

    [Fact]
    public void Create_WhenCreatingCreatesAgain_NamesTheLoop()
    {
        NonReentrantGreetingDelivererFactory? factory = null;
        factory = NonReentrantGreetingDelivererFactory.Over(new FuncFactory((w, o) => factory!.Create(w, o)));

        var ex = Assert.Throws<InvalidOperationException>(() => factory.Create(new Writer(), NullDeliveryObserver.Instance));

        Assert.Contains("already creating one", ex.Message);
    }

    [Fact]
    public void Create_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var factory = NonReentrantGreetingDelivererFactory.Over(new FuncFactory((w, o) => fail ? throw new IOException("x") : Standard(w, o)));

        Assert.Throws<IOException>(() => factory.Create(new Writer(), NullDeliveryObserver.Instance));
        fail = false;

        Assert.NotNull(factory.Create(new Writer(), NullDeliveryObserver.Instance));
    }

    [Fact]
    public void Stack_Safe_PutsTheGuardOutermost_AndIsIdempotent()
    {
        var once = GreetingDelivererFactoryStack.Safe(StandardGreetingDelivererFactory.Instance);

        Assert.IsType<NonReentrantGreetingDelivererFactory>(once);
        Assert.Same(once, GreetingDelivererFactoryStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingDelivererFactory.Over(null!));
}
