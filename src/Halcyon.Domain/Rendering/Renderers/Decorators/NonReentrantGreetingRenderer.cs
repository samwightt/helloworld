using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Rendering.Renderers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> so it refuses to render a greeting from inside the
/// rendering of another. A renderer that renders a nested greeting through the renderer calling
/// it would otherwise recurse until the stack overflowed; with this layer the loop is reported by
/// name, and the shared <see cref="ReentryGuard"/> is released even when rendering fails.
/// </summary>
internal sealed class NonReentrantGreetingRenderer : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>The breach of a greeting rendered from inside the rendering of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("greeting renderer", "to render", "rendering");

    /// <summary>Refuses a rendering started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The renderer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingRenderer(IGreetingRenderer inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a renderer so it cannot be re-entered.</summary>
    /// <param name="renderer">The renderer to guard.</param>
    /// <returns>A renderer that renders one greeting at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingRenderer Over(IGreetingRenderer renderer) => new(renderer);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A greeting is already being rendered.</exception>
    public GreetingText Render(Greeting greeting) =>
        _guard.Compute((Inner, greeting), static state => state.Inner.Render(state.greeting));
}
