using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Rendering.Renderers;

namespace Halcyon.Tests.Domain.Rendering.Renderers;

public class SynchronizedGreetingRendererTests
{
    private sealed class FuncRenderer(Func<Greeting, GreetingText> work) : IGreetingRenderer
    {
        public GreetingText Render(Greeting greeting) => work(greeting);
    }

    [Fact]
    public void Render_PassesTheGreetingToTheInnerRenderer() =>
        Assert.Equal(
            new GreetingText("x"),
            SynchronizedGreetingRenderer.Over(new FuncRenderer(_ => new GreetingText("x"))).Render(Greeting.HelloWorld));

    [Fact]
    public void Render_LetsOnlyOneThreadRenderAtATime()
    {
        var inside = 0;
        var overlapped = false;
        var renderer = SynchronizedGreetingRenderer.Over(new FuncRenderer(_ =>
        {
            overlapped |= Interlocked.Increment(ref inside) > 1;
            Thread.SpinWait(2000);
            Interlocked.Decrement(ref inside);
            return new GreetingText("x");
        }));

        Parallel.For(0, 200, _ => renderer.Render(Greeting.HelloWorld));

        Assert.False(overlapped);
    }

    [Fact]
    public void Render_GivesUpItsTurnWhenTheInnerRendererFails()
    {
        var fail = true;
        var renderer = SynchronizedGreetingRenderer.Over(new FuncRenderer(_ => fail ? throw new IOException("x") : new GreetingText("ok")));

        Assert.Throws<IOException>(() => renderer.Render(Greeting.HelloWorld));
        fail = false;

        Assert.Equal(new GreetingText("ok"), renderer.Render(Greeting.HelloWorld));
    }

    [Fact]
    public void Over_RefusesNull() =>
        Assert.Throws<ArgumentNullException>(() => SynchronizedGreetingRenderer.Over(null!));

    [Fact]
    public void TheStandardStack_SharedByThreads_NeverMistakesAnotherThreadForReentry()
    {
        var shared = RendererStack.Safe(new FuncRenderer(_ => { Thread.SpinWait(500); return new GreetingText("x"); }));

        var failures = new System.Collections.Concurrent.ConcurrentBag<Exception>();
        Parallel.For(0, 400, i =>
        {
            try { shared.Render(new Greeting(new Salutation("Hi" + (i % 50)), new Recipient("Sam"))); }
            catch (Exception e) { failures.Add(e); }
        });

        Assert.Empty(failures);
    }

    [Fact]
    public void TheSynchronizedLayer_WrapsInASynchronizedRenderer() =>
        Assert.IsType<SynchronizedGreetingRenderer>(GreetingRendererLayers.Synchronized.Wrap(new FuncRenderer(_ => new GreetingText("x"))));

    [Fact]
    public void Ordered_AcceptsTheLockOutsideTheGuard()
    {
        var chain = Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.NonReentrant, GreetingRendererLayers.Synchronized]);

        Assert.Same(chain, RendererStack.Ordered(chain));
    }

    [Fact]
    public void Ordered_RefusesTheLockInsideTheGuard()
    {
        var chain = Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.Synchronized, GreetingRendererLayers.NonReentrant]);

        var failure = Assert.Throws<InvalidOperationException>(() => RendererStack.Ordered(chain));

        Assert.Contains("lock outside its re-entrancy guard", failure.Message);
    }

    [Fact]
    public void Ordered_RefusesAStackMissingEitherLayer()
    {
        Assert.Throws<InvalidOperationException>(() =>
            RendererStack.Ordered(Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.Synchronized])));
        Assert.Throws<InvalidOperationException>(() =>
            RendererStack.Ordered(Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.NonReentrant])));
    }
}
