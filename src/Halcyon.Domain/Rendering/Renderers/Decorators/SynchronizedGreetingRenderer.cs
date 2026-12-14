using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Rendering.Renderers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> so threads take turns rendering. Renderers are pooled
/// and shared (<see cref="RendererPool"/>), so several threads can ask the same instance to render at
/// once. Without this layer the re-entrancy guard beneath it cannot tell a second thread from a
/// nested call and would wrongly report "already rendering"; with it, other threads wait their turn
/// and only a genuinely nested call on the same thread (the lock is re-enterable) reaches the guard.
/// </summary>
internal sealed class SynchronizedGreetingRenderer : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>Lets one thread at a time through.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(SynchronizedGreetingRenderer));

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The renderer to share between threads.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SynchronizedGreetingRenderer(IGreetingRenderer inner) : base(inner)
    {
    }

    /// <summary>Wraps a renderer so threads take turns using it.</summary>
    /// <param name="renderer">The renderer to share.</param>
    /// <returns>A renderer that renders for one thread at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static SynchronizedGreetingRenderer Over(IGreetingRenderer renderer) => new(renderer);

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped renderer throws propagates, and the turn is given up.</exception>
    public GreetingText Render(Greeting greeting) =>
        _gate.Compute((Inner, greeting), static state => state.Inner.Render(state.greeting));
}
