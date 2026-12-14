using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Rendering.Renderers.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Renderers;

namespace Halcyon.Tests.Domain.Rendering.Renderers.Decorators;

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

    private sealed class RefusingRenderer(int refusals) : IGreetingRenderer
    {
        private int _calls;

        public GreetingText Render(Greeting greeting) =>
            ++_calls <= refusals ? throw new ArgumentException("Too long.", "text") : new GreetingText("rendered");
    }

    [Fact]
    public void Render_ARefusal_NamesTheRendererTheGreetingAndTheRequestAndKeepsTheCause()
    {
        var failure = Assert.Throws<ArgumentException>(() => GuardedGreetingRenderer.Over(new RefusingRenderer(1)).Render(Greeting.HelloWorld));

        Assert.Equal("The renderer RefusingRenderer could not render the greeting \"Hello World\" (request 1): Too long. (Parameter 'text')", failure.Message);
        Assert.Equal("text", failure.ParamName);
        Assert.IsType<ArgumentException>(failure.InnerException);
    }

    [Fact]
    public void Render_CountsRequestsAndEarlierFailures()
    {
        var guarded = GuardedGreetingRenderer.Over(new RefusingRenderer(2));

        Assert.Throws<ArgumentException>(() => guarded.Render(Greeting.HelloWorld));
        var second = Assert.Throws<ArgumentException>(() => guarded.Render(Greeting.HelloWorld));
        var third = guarded.Render(Greeting.HelloWorld);

        Assert.Contains("(request 2, after 1 earlier failure)", second.Message);
        Assert.Equal(new GreetingText("rendered"), third);
    }

    [Fact]
    public void Render_ManyEarlierFailures_AreCountedInThePlural()
    {
        var guarded = GuardedGreetingRenderer.Over(new RefusingRenderer(3));

        Assert.Throws<ArgumentException>(() => guarded.Render(Greeting.HelloWorld));
        Assert.Throws<ArgumentException>(() => guarded.Render(Greeting.HelloWorld));
        var third = Assert.Throws<ArgumentException>(() => guarded.Render(Greeting.HelloWorld));

        Assert.Contains("(request 3, after 2 earlier failures)", third.Message);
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

    [Fact]
    public void Render_NamesTheGuardedRendererWhenTheGreetingIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => GuardedGreetingRenderer.Over(GreetingRenderer.Using(Punctuation.Standard())).Render(null!));

        Assert.Contains("GreetingRenderer was asked to render a missing greeting.", failure.Message);
    }
}
