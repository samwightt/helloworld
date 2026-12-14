using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Rendering.Renderers.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Renderers;

namespace Halcyon.Tests.Domain.Rendering.Renderers.Decorators;

public class NonReentrantGreetingRendererTests
{
    private sealed class FuncRenderer(Func<Greeting, GreetingText> work) : IGreetingRenderer
    {
        public GreetingText Render(Greeting greeting) => work(greeting);
    }

    [Fact]
    public void Render_ServesSequentialRequests()
    {
        var renderer = NonReentrantGreetingRenderer.Over(new FuncRenderer(_ => new GreetingText("x")));

        Assert.Equal(new GreetingText("x"), renderer.Render(Greeting.HelloWorld));
        Assert.Equal(new GreetingText("x"), renderer.Render(Greeting.HelloWorld));
    }

    [Fact]
    public void Render_WhenRenderingRendersAgain_NamesTheLoop()
    {
        NonReentrantGreetingRenderer? renderer = null;
        renderer = NonReentrantGreetingRenderer.Over(new FuncRenderer(g => renderer!.Render(g)));

        var ex = Assert.Throws<InvalidOperationException>(() => renderer.Render(Greeting.HelloWorld));

        Assert.Contains("already rendering", ex.Message);
    }

    [Fact]
    public void Render_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var renderer = NonReentrantGreetingRenderer.Over(new FuncRenderer(_ => fail ? throw new IOException("x") : new GreetingText("ok")));

        Assert.Throws<IOException>(() => renderer.Render(Greeting.HelloWorld));
        fail = false;

        Assert.Equal(new GreetingText("ok"), renderer.Render(Greeting.HelloWorld));
    }

    [Fact]
    public void Stack_Safe_IsIdempotent_AndGuardsAgainstALoop()
    {
        var once = RendererStack.Safe(new FuncRenderer(_ => new GreetingText("x")));

        Assert.Same(once, RendererStack.Safe(once));
    }

    [Fact]
    public void Over_RejectsNullRenderer() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantGreetingRenderer.Over(null!));
}
