using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Rendering.Renderers.Decorators;

/// <summary>
/// Base for renderers that wrap another <see cref="IGreetingRenderer"/> and add behaviour around
/// it (the Decorator pattern), mirroring the source decorators: the "ask the inner renderer" step
/// is fixed here and each concrete decorator supplies only what it adds in <see cref="Review"/>.
/// </summary>
internal abstract class GreetingRendererDecorator : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>Stores the wrapped renderer.</summary>
    /// <param name="inner">The renderer being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingRendererDecorator(IGreetingRenderer inner) : base(inner)
    {
    }

    /// <summary>Renders with the wrapped renderer and passes the result through <see cref="Review"/>.</summary>
    /// <param name="greeting">The greeting to render.</param>
    /// <returns>The reviewed text.</returns>
    /// <exception cref="Exception">Whatever the wrapped renderer or <see cref="Review"/> throws propagates.</exception>
    public GreetingText Render(Greeting greeting) => Review(Inner.Render(greeting));

    /// <summary>
    /// The one step a concrete decorator supplies (a Template Method hook): what to do with the
    /// text the wrapped renderer returned.
    /// </summary>
    /// <param name="text">What the wrapped renderer returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The text this decorator supplies.</returns>
    protected abstract GreetingText Review(GreetingText? text);
}
