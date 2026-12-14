using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Output.Sinks.Factories;

/// <summary>The standard layers of the line sink factory stack, one named instance per concern.</summary>
internal static class LineSinkFactoryLayers
{
    /// <summary>The layer that refuses to create a sink from inside the creation of one.</summary>
    public static ILineSinkFactoryLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant creation.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), ILineSinkFactoryLayer
    {
        /// <inheritdoc />
        public ILineSinkFactory Wrap(ILineSinkFactory inner) => NonReentrantLineSinkFactory.Over(inner);
    }

    /// <summary>The layer that turns a factory creating no sink into a named failure.</summary>
    public static ILineSinkFactoryLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks created sinks are present.</summary>
    private sealed class CheckedLayer() : Named("Checked"), ILineSinkFactoryLayer
    {
        /// <inheritdoc />
        public ILineSinkFactory Wrap(ILineSinkFactory inner) => CheckedLineSinkFactory.Over(inner);
    }
}
