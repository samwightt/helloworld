using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Application.Stacking;

/// <summary>The standard layers of the application stack, one named instance per concern.</summary>
internal static class ApplicationLayers
{
    /// <summary>The layer that fails an application which finishes without an exit code.</summary>
    public static IApplicationLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that refuses to run from inside a run, reporting a looping decorator chain by name.</summary>
    public static IApplicationLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that makes runs take turns across threads.</summary>
    public static IApplicationLayer Synchronized { get; } = new SynchronizedLayer();

    /// <summary>The layer that checks the exit code an application returns.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IApplicationLayer
    {
        /// <inheritdoc />
        public IApplication Wrap(IApplication inner) => CheckedApplication.Over(inner);
    }

    /// <summary>The layer that guards against re-entrant runs.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IApplicationLayer
    {
        /// <inheritdoc />
        public IApplication Wrap(IApplication inner) => NonReentrantApplication.Over(inner);
    }

    /// <summary>The layer that serialises runs.</summary>
    private sealed class SynchronizedLayer() : Named("Synchronized"), IApplicationLayer
    {
        /// <inheritdoc />
        public IApplication Wrap(IApplication inner) => SynchronizedApplication.Over(inner);
    }
}
