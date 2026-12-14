using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Domain.Sources.Stacking;

using Halcyon.Domain.Sources;

/// <summary>
/// Assembles the production layers around a greeting source, in one place, like the other stacks:
/// the standard layers are folded innermost first. Delivery asks for "a source, made safe" instead of choosing decorators itself.
/// </summary>
internal static class GreetingSourceStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingSourceLayer> Layers =
        Chain<IGreetingSourceLayer>.Of([GreetingSourceLayers.Checked, GreetingSourceLayers.NonReentrant])
            .ValidatorInnermost(GreetingSourceLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(GreetingSourceLayers.NonReentrant);

    /// <summary>Wraps a greeting source in the standard layers, unless it already carries them.</summary>
    /// <param name="source">The greeting source to make safe.</param>
    /// <returns>
    /// A greeting source that delegates to <paramref name="source"/> and verifies what it produces; a source
    /// that is already the outermost layer of this stack is returned as it is, so layering twice is harmless.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static IGreetingSource Safe(IGreetingSource source) =>
        Layers.WrappedOnce<IGreetingSource, NonReentrantGreetingSource>(Argument.NotNull(source), static (inner, layer) => layer.Wrap(inner));
}
