using Halcyon.Composition.Observation.Observers;
using Halcyon.Composition.Observation;
using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Composition.Observation.Stacking;

/// <summary>The standard layers of the application observer stack, one named instance per concern.</summary>
internal static class ApplicationObserverLayers
{
    /// <summary>The layer that lets an observer hear about a run only as "starting", then "finished".</summary>
    public static IApplicationObserverLayer Ordered { get; } = new OrderedLayer();

    /// <summary>The layer that enforces the order of a run's notifications.</summary>
    private sealed class OrderedLayer() : Named("Ordered"), IApplicationObserverLayer
    {
        /// <inheritdoc />
        public IApplicationObserver Wrap(IApplicationObserver inner) => OrderedApplicationObserver.Over(inner);
    }

    /// <summary>The layer that refuses a missing outcome before any observer is told.</summary>
    public static IApplicationObserverLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing outcomes.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IApplicationObserverLayer
    {
        /// <inheritdoc />
        public IApplicationObserver Wrap(IApplicationObserver inner) => GuardedApplicationObserver.Over(inner);
    }
}
