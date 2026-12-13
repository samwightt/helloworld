using Halcyon.Application.Delivery.Pipeline.Factories;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Tests.Application.Delivery.Pipeline.Factories;

public class NonReentrantDeliveryPipelineFactoryTests
{
    private sealed class Writer : IGreetingWriter
    {
        public void Write(Greeting greeting)
        {
        }
    }

    private sealed class FuncFactory(Func<DeliveryPlan, DeliveryPipeline> work) : IDeliveryPipelineFactory
    {
        public DeliveryPipeline Create(DeliveryPlan plan) => work(plan);
    }

    private static DeliveryPlan Plan() => DeliveryPlan.Silently(Greeting.HelloWorld, new Writer());

    [Fact]
    public void Create_ServesSequentialRequests()
    {
        var factory = NonReentrantDeliveryPipelineFactory.Over(StandardDeliveryPipelineFactory.Instance);

        Assert.NotNull(factory.Create(Plan()));
        Assert.NotNull(factory.Create(Plan()));
    }

    [Fact]
    public void Create_WhenCreatingCreatesAgain_NamesTheLoop()
    {
        NonReentrantDeliveryPipelineFactory? factory = null;
        factory = NonReentrantDeliveryPipelineFactory.Over(new FuncFactory(p => factory!.Create(p)));

        var ex = Assert.Throws<InvalidOperationException>(() => factory.Create(Plan()));

        Assert.Contains("already creating one", ex.Message);
    }

    [Fact]
    public void Create_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var factory = NonReentrantDeliveryPipelineFactory.Over(new FuncFactory(p =>
            fail ? throw new IOException("x") : StandardDeliveryPipelineFactory.Instance.Create(p)));

        Assert.Throws<IOException>(() => factory.Create(Plan()));
        fail = false;

        Assert.NotNull(factory.Create(Plan()));
    }

    [Fact]
    public void Stack_Safe_PutsTheGuardOutermost_AndIsIdempotent()
    {
        var once = DeliveryPipelineFactoryStack.Safe(StandardDeliveryPipelineFactory.Instance);

        Assert.IsType<NonReentrantDeliveryPipelineFactory>(once);
        Assert.Same(once, DeliveryPipelineFactoryStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantDeliveryPipelineFactory.Over(null!));
}
