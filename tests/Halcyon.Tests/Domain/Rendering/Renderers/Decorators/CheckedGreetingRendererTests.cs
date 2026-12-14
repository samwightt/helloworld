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

    private sealed class EmptyThenFine : IGreetingRenderer
    {
        private int _calls;

        public GreetingText Render(Greeting greeting) => ++_calls == 2 ? GreetingText.Of("x") : null!;
    }

    [Fact]
    public void Render_SaysWhichRequestCameBackEmpty()
    {
        var renderer = CheckedGreetingRenderer.Over(new EmptyThenFine());

        var first = Assert.Throws<InvalidOperationException>(() => renderer.Render(Greeting.HelloWorld));
        renderer.Render(Greeting.HelloWorld);
        var third = Assert.Throws<InvalidOperationException>(() => renderer.Render(Greeting.HelloWorld));

        Assert.DoesNotContain("(request", first.Message);
        Assert.EndsWith("(request 3, after 1 earlier failure)", third.Message);
    }
}
