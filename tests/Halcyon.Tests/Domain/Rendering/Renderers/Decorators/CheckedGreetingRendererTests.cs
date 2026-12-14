using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Rendering.Renderers;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering.Renderers.Decorators;

public class CheckedGreetingRendererTests
{
    private sealed class NullReturningRenderer : IGreetingRenderer
    {
        public GreetingText Render(Greeting greeting) => null!;
    }

    [Fact]
    public void Render_PassesTheWrappedTextThrough()
    {
        var inner = GreetingRenderer.Using(Punctuation.Standard());

        Assert.Equal(inner.Render(Greeting.HelloWorld), CheckedGreetingRenderer.Over(inner).Render(Greeting.HelloWorld));
    }

    [Fact]
    public void Render_FailsClearlyWhenTheWrappedRendererReturnsNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(
            () => CheckedGreetingRenderer.Over(new NullReturningRenderer()).Render(Greeting.HelloWorld));

        Assert.Contains("no text", failure.Message);
    }

    [Fact]
    public void Render_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingRenderer.Over(GreetingRenderer.Using(Punctuation.Standard())).Render(null!));

    [Fact]
    public void Over_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedGreetingRenderer.Over(null!));

    [Fact]
    public void ToRenderer_HandsOutAGuardedRenderer() =>
        Assert.IsType<GuardedGreetingRenderer>(Punctuation.Standard().ToRenderer());
}
