namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// The role of turning a <see cref="Greeting"/> into finished <see cref="GreetingText"/> (a Strategy
/// interface). Callers depend on the role rather than on <see cref="GreetingRenderer"/>, so
/// behaviour can be layered around rendering by decorators without callers changing.
/// </summary>
internal interface IGreetingRenderer
{
    /// <summary>Renders a greeting as finished text.</summary>
    /// <param name="greeting">The greeting to render.</param>
    /// <returns>The rendered, non-blank text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The rendered line is blank.</exception>
    GreetingText Render(Greeting greeting);
}
