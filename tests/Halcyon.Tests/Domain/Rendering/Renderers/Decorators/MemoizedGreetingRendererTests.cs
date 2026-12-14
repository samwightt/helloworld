using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Rendering.Renderers.Stacking;
using Halcyon.Domain;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Rendering.Renderers;

namespace Halcyon.Tests.Domain.Rendering.Renderers.Decorators;

public class MemoizedGreetingRendererTests
{
    private sealed class CountingRenderer : IGreetingRenderer
    {
        public int Calls;

        public GreetingText Render(Greeting greeting)
        {
            Interlocked.Increment(ref Calls);
            return new GreetingText(greeting.ToString()!.Length == 0 ? "x" : "rendered");
        }
    }

    private sealed class FailingOnceRenderer : IGreetingRenderer
    {
        private bool _failed;

        public GreetingText Render(Greeting greeting)
        {
            if (!_failed)
            {
                _failed = true;
                throw new IOException("boom");
            }

            return new GreetingText("ok");
        }
    }

    [Fact]
    public void Render_RendersAnEqualGreetingOnce_AndReturnsTheSameText()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner);

        var first = renderer.Render(Greeting.HelloWorld);
        var second = renderer.Render(Greeting.Of(new Salutation("Hello"), new Recipient("World")));

        Assert.Same(first, second);
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Render_RendersEachDistinctGreetingSeparately()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner);

        renderer.Render(Greeting.HelloWorld);
        renderer.Render(Greeting.Of(new Salutation("Hi"), new Recipient("Sam")));

        Assert.Equal(2, inner.Calls);
    }

    [Fact]
    public void Render_UnderRacingCallers_RendersOnce()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner);

        Enumerable.Range(0, 8).AsParallel().ForAll(_ => renderer.Render(Greeting.HelloWorld));

        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Render_DoesNotRememberAFailure()
    {
        var renderer = MemoizedGreetingRenderer.Over(new FailingOnceRenderer());

        Assert.Throws<IOException>(() => renderer.Render(Greeting.HelloWorld));

        Assert.Equal(new GreetingText("ok"), renderer.Render(Greeting.HelloWorld));
    }

    [Fact]
    public void Render_RejectsAMissingGreeting() =>
        Assert.Throws<ArgumentNullException>(() => MemoizedGreetingRenderer.Over(new CountingRenderer()).Render(null!));

    [Fact]
    public void Over_RejectsNullRenderer() =>
        Assert.Throws<ArgumentNullException>(() => MemoizedGreetingRenderer.Over(null!));

    [Fact]
    public void Stack_Safe_MemoizesBehindTheChecks()
    {
        var inner = new CountingRenderer();
        var safe = RendererStack.Safe(inner);

        safe.Render(Greeting.HelloWorld);
        safe.Render(Greeting.HelloWorld);

        Assert.Equal(1, inner.Calls);
    }

    private static Greeting Named(string name) => Greeting.Of(Salutation.Hello, new Recipient(name));

    [Fact]
    public void Render_ForgetsTheOldestGreetingWhenTheMemoIsFull()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner, 2);

        renderer.Render(Named("a"));
        renderer.Render(Named("b"));
        renderer.Render(Named("c"));
        Assert.Equal(3, inner.Calls);

        renderer.Render(Named("b"));
        renderer.Render(Named("c"));
        Assert.Equal(3, inner.Calls);

        renderer.Render(Named("a"));
        Assert.Equal(4, inner.Calls);
    }

    [Fact]
    public void Render_WithRoomForEveryGreeting_NeverRendersTwice()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner, 3);

        foreach (var name in new[] { "a", "b", "c", "a", "b", "c" })
        {
            renderer.Render(Named(name));
        }

        Assert.Equal(3, inner.Calls);
    }

    [Fact]
    public void Over_RejectsACapacityThatIsNotPositive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MemoizedGreetingRenderer.Over(new CountingRenderer(), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => MemoizedGreetingRenderer.Over(new CountingRenderer(), -1));
    }

    [Fact]
    public void DefaultCapacity_HoldsThirtyTwoGreetings()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner);

        for (var round = 0; round < 2; round++)
        {
            for (var n = 0; n < MemoizedGreetingRenderer.DefaultCapacity; n++)
            {
                renderer.Render(Named($"r{n}"));
            }
        }

        Assert.Equal(32, inner.Calls);
    }

    [Fact]
    public void Render_AGreetingThatIsUsedAgainSurvivesWhileTheLeastRecentlyUsedIsForgotten()
    {
        var inner = new CountingRenderer();
        var renderer = MemoizedGreetingRenderer.Over(inner, 2);

        renderer.Render(Named("a"));
        renderer.Render(Named("b"));
        renderer.Render(Named("a"));
        renderer.Render(Named("c"));
        Assert.Equal(3, inner.Calls);

        renderer.Render(Named("a"));
        Assert.Equal(3, inner.Calls);

        renderer.Render(Named("b"));
        Assert.Equal(4, inner.Calls);
    }
}
