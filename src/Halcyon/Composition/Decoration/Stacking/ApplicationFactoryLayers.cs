using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Factories;

namespace Halcyon.Composition.Decoration.Stacking;

/// <summary>The standard layers of the application factory stack, one named instance per concern.</summary>
internal static class ApplicationFactoryLayers
{
    /// <summary>The layer that turns a factory creating no application into a named failure.</summary>
    public static IApplicationFactoryLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that refuses to create from inside a creation, reporting a looping factory graph by name.</summary>
    public static IApplicationFactoryLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that makes creations take turns across threads.</summary>
    public static IApplicationFactoryLayer Synchronized { get; } = new SynchronizedLayer();

    /// <summary>The layer that checks created applications are present.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IApplicationFactoryLayer
    {
        /// <inheritdoc />
        public IApplicationFactory Wrap(IApplicationFactory inner) => CheckedApplicationFactory.Over(inner);
    }

    /// <summary>The layer that guards against re-entrant creation.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IApplicationFactoryLayer
    {
        /// <inheritdoc />
        public IApplicationFactory Wrap(IApplicationFactory inner) => NonReentrantApplicationFactory.Over(inner);
    }

    /// <summary>The layer that serialises creations.</summary>
    private sealed class SynchronizedLayer() : Named("Synchronized"), IApplicationFactoryLayer
    {
        /// <inheritdoc />
        public IApplicationFactory Wrap(IApplicationFactory inner) => SynchronizedApplicationFactory.Over(inner);
    }
}
