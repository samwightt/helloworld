namespace Halcyon.Domain.Rendering.Renderers.Stacking;

/// <summary>
/// One layer of the standard renderer stack (a Strategy for how to wrap a renderer): adds a single
/// concern around the renderer beneath it. A layer knows what it adds but not where in the stack it
/// sits, so the order lives in <see cref="RendererStack"/> alone.
/// </summary>
internal interface IGreetingRendererLayer
{
    /// <summary>Wraps a renderer with this layer's concern.</summary>
    /// <param name="inner">The renderer beneath this layer.</param>
    /// <returns>A renderer that renders through <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IGreetingRenderer Wrap(IGreetingRenderer inner);
}
