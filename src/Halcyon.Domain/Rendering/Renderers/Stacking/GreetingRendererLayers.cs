using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Rendering.Renderers.Stacking;

/// <summary>The standard layers of the renderer stack, one named instance per concern.</summary>
internal static class GreetingRendererLayers
{
    /// <summary>The layer that renders each distinct greeting once.</summary>
    public static IGreetingRendererLayer Memoized { get; } = new MemoizedLayer();

    /// <summary>The layer that remembers rendered text.</summary>
    private sealed class MemoizedLayer() : Named($"Memoized (up to {MemoizedGreetingRenderer.DefaultCapacity} greetings)"), IGreetingRendererLayer
    {
        /// <inheritdoc />
        public IGreetingRenderer Wrap(IGreetingRenderer inner) => MemoizedGreetingRenderer.Over(inner);
    }

    /// <summary>The layer that makes threads take turns rendering.</summary>
    public static IGreetingRendererLayer Synchronized { get; } = new SynchronizedLayer();

    /// <summary>The layer that serialises rendering between threads.</summary>
    private sealed class SynchronizedLayer() : Named("Synchronized"), IGreetingRendererLayer
    {
        /// <inheritdoc />
        public IGreetingRenderer Wrap(IGreetingRenderer inner) => SynchronizedGreetingRenderer.Over(inner);
    }

    /// <summary>The layer that refuses to render a greeting from inside the rendering of one.</summary>
    public static IGreetingRendererLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant rendering.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IGreetingRendererLayer
    {
        /// <inheritdoc />
        public IGreetingRenderer Wrap(IGreetingRenderer inner) => NonReentrantGreetingRenderer.Over(inner);
    }

    /// <summary>The layer that fails a renderer which returns no text.</summary>
    public static IGreetingRendererLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks the text a renderer returns.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IGreetingRendererLayer
    {
        /// <inheritdoc />
        public IGreetingRenderer Wrap(IGreetingRenderer inner) => CheckedGreetingRenderer.Over(inner);
    }

    /// <summary>The layer that refuses a missing greeting before the renderer sees it.</summary>
    public static IGreetingRendererLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing greetings.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IGreetingRendererLayer
    {
        /// <inheritdoc />
        public IGreetingRenderer Wrap(IGreetingRenderer inner) => GuardedGreetingRenderer.Over(inner);
    }
}
