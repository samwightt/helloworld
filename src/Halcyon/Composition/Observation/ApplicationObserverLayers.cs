namespace Halcyon.Composition.Observation;

/// <summary>The standard layers of the application observer stack, one named instance per concern.</summary>
internal static class ApplicationObserverLayers
{
    /// <summary>The layer that refuses a missing outcome before any observer is told.</summary>
    public static IApplicationObserverLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing outcomes.</summary>
    private sealed class GuardedLayer : IApplicationObserverLayer
    {
        /// <inheritdoc />
        public IApplicationObserver Wrap(IApplicationObserver inner) => GuardedApplicationObserver.Over(inner);
    }
}
