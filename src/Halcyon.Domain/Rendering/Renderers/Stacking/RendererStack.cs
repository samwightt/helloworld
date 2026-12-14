using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Domain.Rendering.Renderers.Stacking;

/// <summary>
/// Assembles the production layers around a greeting renderer, in one place, like the output
/// layer's stacks: the renderer's text is checked and its input guarded (guard outermost, so a
/// missing greeting never reaches it). A layer added later is added once, here.
/// </summary>
internal static class RendererStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingRendererLayer> Layers =
        Chain<IGreetingRendererLayer>.Of([GreetingRendererLayers.Checked, GreetingRendererLayers.Memoized, GreetingRendererLayers.NonReentrant, GreetingRendererLayers.Synchronized, GreetingRendererLayers.Guarded])
            .ValidatorInnermost(GreetingRendererLayers.Checked)
            .DistinctLayerTypes()
            .LockOutsideGuard(GreetingRendererLayers.Synchronized, GreetingRendererLayers.NonReentrant)
            .ArgumentGuardOutermost(GreetingRendererLayers.Guarded);

    /// <summary>Wraps a renderer in the standard layers.</summary>
    /// <param name="renderer">The renderer to make safe.</param>
    /// <returns>A renderer that renders with <paramref name="renderer"/>, guarding its input and verifying its text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static IGreetingRenderer Safe(IGreetingRenderer renderer) =>
        Layers.WrappedOnce<IGreetingRenderer, GuardedGreetingRenderer>(Argument.NotNull(renderer), static (inner, layer) => layer.Wrap(inner));
}
