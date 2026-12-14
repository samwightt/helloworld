using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> so a missing greeting is refused before the
/// renderer sees it, with the same <see cref="ArgumentNullException"/> whichever renderer is behind
/// it. The guard every other stack in the solution has at its door (formatters, writers), so no
/// renderer implementation has to check its own input.
/// </summary>
internal sealed class GuardedGreetingRenderer : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The renderer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedGreetingRenderer(IGreetingRenderer inner) : base(inner)
    {
    }

    /// <summary>Wraps a renderer so greetings are checked before it sees them.</summary>
    /// <param name="renderer">The renderer to guard.</param>
    /// <returns>A renderer that refuses a missing greeting and otherwise renders with <paramref name="renderer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static GuardedGreetingRenderer Over(IGreetingRenderer renderer) => new(renderer);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public GreetingText Render(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        return Inner.Render(greeting);
    }
}
