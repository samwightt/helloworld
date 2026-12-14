using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// Assembles the production layers around a greeting renderer, in one place, like the output
/// layer's stacks: the renderer's text is checked and its input guarded (guard outermost, so a
/// missing greeting never reaches it). A layer added later is added once, here.
/// </summary>
internal static class RendererStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingRendererLayer> Layers = Ordered(
        Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.Checked, GreetingRendererLayers.Memoized, GreetingRendererLayers.NonReentrant, GreetingRendererLayers.Synchronized, GreetingRendererLayers.Guarded]));

    /// <summary>
    /// Checks the one ordering rule that is easy to get backwards: the lock must be outside the
    /// re-entrancy guard. Inside it, a second thread would reach the guard and be mistaken for a nested
    /// call; outside it, only a real nested call on the same thread does.
    /// </summary>
    /// <param name="layers">The layers, innermost first.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="InvalidOperationException">The synchronized layer is not outside the non-reentrant layer.</exception>
    internal static Chain<IGreetingRendererLayer> Ordered(Chain<IGreetingRendererLayer> layers)
    {
        var links = layers.Links;
        var lockAt = IndexOf(links, GreetingRendererLayers.Synchronized);
        var guardAt = IndexOf(links, GreetingRendererLayers.NonReentrant);
        Breach.Of("The renderer stack must take its lock outside its re-entrancy guard, or other threads look like nested calls.")
            .UnlessHolds(lockAt > guardAt && guardAt >= 0);
        return layers;
    }

    /// <summary>Finds where a layer stands in the stack.</summary>
    /// <param name="links">The layers, innermost first.</param>
    /// <param name="layer">The layer to look for.</param>
    /// <returns>The zero-based position, or -1 if the layer is not in the stack.</returns>
    private static int IndexOf(IReadOnlyList<IGreetingRendererLayer> links, IGreetingRendererLayer layer)
    {
        for (var position = 0; position < links.Count; position++)
        {
            if (ReferenceEquals(links[position], layer))
            {
                return position;
            }
        }

        return -1;
    }

    /// <summary>Wraps a renderer in the standard layers.</summary>
    /// <param name="renderer">The renderer to make safe.</param>
    /// <returns>A renderer that renders with <paramref name="renderer"/>, guarding its input and verifying its text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static IGreetingRenderer Safe(IGreetingRenderer renderer) =>
        Layers.WrappedOnce<IGreetingRenderer, GuardedGreetingRenderer>(Argument.NotNull(renderer), static (inner, layer) => layer.Wrap(inner));
}
