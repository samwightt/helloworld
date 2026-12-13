using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Renderers;

namespace Halcyon.Tests.Domain.Rendering.Renderers;

public class GuardedGreetingRendererTests
{
    private sealed class CountingRenderer : IGreetingRenderer
    {
        public int Calls { get; private set; }

        public GreetingText Render(Greeting greeting)
        {
            Calls++;
            return new GreetingText("rendered");
        }
    }

    private sealed class NullRenderer : IGreetingRenderer
    {
        public GreetingText Render(Greeting greeting) => null!;
    }

    [Fact]
    public void Render_PassesPresentGreetingsToTheWrappedRenderer()
    {
        var inner = new CountingRenderer();

        Assert.Equal(new GreetingText("rendered"), GuardedGreetingRenderer.Over(inner).Render(Greeting.HelloWorld));
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Render_RefusesAMissingGreetingBeforeTheRendererSeesIt()
    {
        var inner = new CountingRenderer();

        var failure = Assert.Throws<ArgumentNullException>(() => GuardedGreetingRenderer.Over(inner).Render(null!));

        Assert.Equal("greeting", failure.ParamName);
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Over_RejectsANullRenderer() =>
        Assert.Throws<ArgumentNullException>(() => GuardedGreetingRenderer.Over(null!));

    [Fact]
    public void Layers_WrapInTheirOwnDecorator()
    {
        Assert.IsType<GuardedGreetingRenderer>(GreetingRendererLayers.Guarded.Wrap(new CountingRenderer()));
        Assert.IsType<CheckedGreetingRenderer>(GreetingRendererLayers.Checked.Wrap(new CountingRenderer()));
    }

    [Fact]
    public void Layers_RejectANullRenderer()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingRendererLayers.Guarded.Wrap(null!));
        Assert.Throws<ArgumentNullException>(() => GreetingRendererLayers.Checked.Wrap(null!));
    }

    [Fact]
    public void Stack_GuardsOutsideTheCheck()
    {
        var inner = new CountingRenderer();
        var stacked = RendererStack.Safe(inner);

        Assert.IsType<GuardedGreetingRenderer>(stacked);
        Assert.Throws<ArgumentNullException>(() => stacked.Render(null!));
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Stack_ChecksTheTextTheRendererReturns() =>
        Assert.Throws<InvalidOperationException>(() => RendererStack.Safe(new NullRenderer()).Render(Greeting.HelloWorld));

    [Fact]
    public void Stack_RejectsANullRenderer() =>
        Assert.Throws<ArgumentNullException>(() => RendererStack.Safe(null!));

    [Fact]
    public void Render_OfAGreetingGoesThroughTheStack() =>
        Assert.Throws<ArgumentNullException>(() => Greeting.HelloWorld.Render(null!));
}
