using Halcyon.Composition.Observation.Observers;
using Halcyon.Composition.Observation;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Composition.Support;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Composition.Observation.Stacking;

/// <summary>
/// Assembles the production layers around an application observer, in one place, like the stacks
/// of the delivery path: the standard layers are folded innermost first, so a missing outcome is
/// refused at the door whichever observers sit behind it. The observed application asks for "an
/// observer, made safe" instead of choosing decorators itself.
/// </summary>
internal static class ApplicationObserverStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IApplicationObserverLayer> Layers =
        Chain<IApplicationObserverLayer>.Of([ApplicationObserverLayers.Ordered, ApplicationObserverLayers.Guarded])
            .ArgumentGuardOutermost(ApplicationObserverLayers.Guarded);

    /// <summary>Wraps an observer in the standard layers.</summary>
    /// <param name="observer">The observer to make safe.</param>
    /// <returns>An observer that tells <paramref name="observer"/> only of outcomes that exist.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static IApplicationObserver Safe(IApplicationObserver observer) =>
        Layers.WrappedOnce<IApplicationObserver, GuardedApplicationObserver>(Require.NotNull(observer), static (inner, layer) => layer.Wrap(inner));
}
